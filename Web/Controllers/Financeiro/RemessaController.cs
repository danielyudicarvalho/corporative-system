namespace MVC.Controllers.Financeiro
{
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.Remessa;
    using Architecture;
    using AutoMapper;
    using BoletoNet;
    using Business.Logic.Financeiro;
    using Commons.Log;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Financeiro.Poco;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public class RemessaController : BaseController
    {
        private readonly RemessaBusiness business;
        private const string controller = "Remessa";
        private readonly IBoletoNetApplication _boletoNetApp;

        public RemessaController(IBoletoNetApplication boletoNetApp)
        {
            business = new RemessaBusiness();
            _boletoNetApp = boletoNetApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            return View("~/Views/Financeiro/Remessa/Index.cshtml", new ConsultaRemessaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult PesquisaRemessa(ConsultaRemessaViewModel viewModel)
        {
            business.Entidade = Mapper.Map<Domain.Logic.Entities.Financeiro.Remessa>(viewModel);
            business.PaginaAtual = viewModel.PaginaAtual;
            business.UsuarioLogado = UsuarioLogado;
            business.ConsultarPaginacao();
            viewModel.QtdItens = business.QtdtItens;
            viewModel.QtdPaginas = business.QtdPaginas;
            viewModel.Remessas = business.Remessas;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Financeiro/Remessa/_ResultadoPesquisa.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Nova", controller)]
        public ActionResult Nova()
        {
            return View("~/Views/Financeiro/Remessa/Inserir.cshtml", new RemessaViewModel());
        }

        [HttpPost, PermissaoAcesso("Nova", controller)]
        public async Task<ActionResult> Nova(RemessaViewModel viewModel)
        {
            var rem = Mapper.Map<RemessaQuantidade>(viewModel);
            var remessas = await GerarRemessa(rem);

            var vm = new ConsultaRemessaViewModel();

            if (remessas.Any())
            {
                vm.Remessas = business.Obter(remessas.Select(x => x.RemessaID).ToList());
                vm.QtdItens = vm.Remessas.Count();
            }

            EmiteMensagem(business.ObterMensagens());

            return View("~/Views/Financeiro/Remessa/Visualizar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Nova", controller)]
        public ActionResult CalcularRemessa(RemessaViewModel viewModel)
        {
            var rem = Mapper.Map<RemessaQuantidade>(viewModel);
            business.UsuarioLogado = UsuarioLogado;
            viewModel.QuantidadeRemessas = business.CalculaRemessa(rem);

            return PartialView("~/Views/Financeiro/Remessa/_ResultadoRemessa.cshtml", viewModel);
        }

        private Task<List<Domain.Logic.Entities.Financeiro.Remessa>> GerarRemessa(RemessaQuantidade remessaQuantidade)
        {
            var grupos = new GrupoParticionamentoBusiness().ObterTodosAtivos().ToList();
            var remessas = new List<Domain.Logic.Entities.Financeiro.Remessa>();
            business.UsuarioLogado = UsuarioLogado;

            foreach (var grupo in grupos)
            {
                business.EhValido = true;
                business.GerarRemessa(grupo, remessaQuantidade);

                if (!business.EhValido) continue;

                try
                {
                    var boletos = _boletoNetApp.ObterBoletosNoFormatoBoletoNET(business.Entidade.Boletos.Select(x => x.BoletoID).ToList());
                    var boleto = boletos.First();
                    var b = new Boletos();

                    foreach (var bol in boletos)
                    {
                        bol.Cedente.NumeroSequencial = business.Entidade.Numero;
                        b.Add(bol);
                    }

                    var objRemessa = new ArquivoRemessa(TipoArquivo.CNAB240)
                    {
                        NumeroConvenio = boletos.First().Cedente.Convenio.ToString(),
                        NumeroArquivoRemessa = business.Entidade.Numero
                    };
                    //cedente.Codigo; // no Banco do Brasil é o Cnpj.

                    var dirInfo = new DirectoryInfo(Server.MapPath(Configuracao.PathImagensUsuario));
                    var path = Path.Combine(dirInfo.FullName, business.Entidade.NumeroRemessa + ".REM");

                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

                    var objFileStream = System.IO.File.Create(path);
                    objRemessa.GerarArquivoRemessa(boleto.Cedente.Convenio.ToString(), boleto.Banco, boleto.Cedente, b, objFileStream, business.Entidade.Numero);
                    var arquivo = remessaQuantidade.BoletosParaImpressaoCaixa ? AlterarIdentificacaoDaEmissaoOuEntregaDoBoleto(path) : System.IO.File.ReadAllBytes(path);

                    business.Entidade.Anexo = new Anexo { Arquivo = arquivo, NomeArquivo = business.Entidade.NumeroRemessa + ".REM" };
                    business.Inserir(WebConfig.NomeDoBancoArquivoAtivo);

                    if (business.EhValido) remessas.Add(business.Entidade);

                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }
                catch (Exception ex)
                {
                    new NLogLogger().Error(ex);
                }
            }

            return Task.Run(() => remessas);
        }
        private byte[] AlterarIdentificacaoDaEmissaoOuEntregaDoBoleto(string arquivoRemessa)
        {
            byte[] arquivo;

            using (var ms = new MemoryStream())
            {
                using (var tx = new StreamWriter(ms))
                {
                    using (var reader = new StreamReader(arquivoRemessa))
                    {
                        string linha;
                        while ((linha = reader.ReadLine()) != null)
                        {
                            var segmentoRegistro = linha.Substring(13, 1);
                            if (segmentoRegistro != "P")
                            {
                                tx.WriteLine(linha);
                                continue;
                            }

                            var stringBuilder = new StringBuilder(linha);
                            var identificacaoDaEmissaoDoBoleto = stringBuilder[60];
                            var identificacaoDaEntregaDoBoleto = stringBuilder[61];

                            if (identificacaoDaEmissaoDoBoleto != '1')
                                stringBuilder[60] = '1';

                            if (identificacaoDaEntregaDoBoleto != '1')
                                stringBuilder[61] = '1';

                            tx.WriteLine(stringBuilder.ToString());
                        }

                        tx.Flush();
                        ms.Flush();
                        arquivo = ms.ToArray();
                    }
                }
            }

            return arquivo;
        }
    }
}