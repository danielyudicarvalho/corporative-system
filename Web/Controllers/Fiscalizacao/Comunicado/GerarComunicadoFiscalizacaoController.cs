namespace MVC.Controllers.Fiscalizacao.Comunicado
{
    using Application.ViewModel.Fiscalizacao.Comunicado;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Fiscalizacao.Comunicado;
    using Commons.Util;
    using Controllers.Cadastro.Componentes;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using Hubs;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public partial class ComunicadoFiscalizacaoController
    {
        [PermissaoAcesso("Gerar", controller)]
        public ActionResult SelecionarFichaVisita()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new GerarComunicadoFiscalizacaoViewModel
            {
                Fiscais = pessoaFisicaApp.ObterPessoasAgentesFiscaisAtivosSelectList()

            };
            return View("~/Views/Fiscalizacao/Comunicado/Gerar/SelecionarFichaVisita.cshtml", vm);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult Gerar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            fichaVisitaBusiness.VerificaSePodeGerarComunicado(id);
            if (!fichaVisitaBusiness.EhValido)
            {
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("SelecionarFichaVisita");
            }

            var vm = new GerarComunicadoAutoPoco
            {
                FichaVisitaID = id,
                Irregularidades = irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(id)
            };
            return View("~/Views/Fiscalizacao/Comunicado/Gerar/Gerar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Gerar", controller)]
        public ActionResult Gerar(GerarComunicadoAutoPoco vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            fichaVisitaBusiness.VerificaSePodeGerarComunicado(vm.FichaVisitaID);
            if (!fichaVisitaBusiness.EhValido)
            {
                AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("SelecionarFichaVisita");
            }

            var responsaveisComEnderecoInformado = vm.EnderecosComunicado.Where(e => e.EnderecoComunicado != null).Select(x => x.ResponsavelFichaVisitaID);
            vm.Irregularidades = irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(vm.FichaVisitaID);
            vm.Irregularidades = vm.Irregularidades.Where(i => responsaveisComEnderecoInformado.Contains(i.AtividadeResponsavelFichaVisita.ResponsavelFichaVisitaID));
            business.ValidarGeracaoComunicado(vm, enderecoFichaVisitaBusiness);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            var usuario = UsuarioLogado;
            Task.Factory.StartNew(() =>
            {
                var gerarComunicadoHub = new GerarComunicadoHub();
                Thread.Sleep(5000);
                var processados = 0;
                var total = vm.Irregularidades.Count();

                foreach (var irregularidade in vm.Irregularidades.Where(x => !x.AutosDeInfracao.Any()))
                {
                    var enderecoComunicado = vm.EnderecosComunicado.First(x => x.ResponsavelFichaVisitaID == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.ResponsavelFichaVisitaID);
                    var enviarComunicadoPorEmail = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.EmailFoiInformado && (enderecoComunicado.EnviarComunicadoPorEmail || vm.EnviarTodosComunicadoPorEmail);
                    var mensagensErro = string.Empty;
                    var mensagensAviso = string.Empty;
                    var comunicadoFiscalizacaoBusiness = new ComunicadoFiscalizacaoBusiness()
                    {
                        UsuarioLogado = usuario,
                        EnviarEmailNotificador = EnviarEmailNotificador
                    };
                    comunicadoFiscalizacaoBusiness.Gerar(irregularidade, enderecoComunicado.EnderecoComunicado, enviarComunicadoPorEmail, Configuracao.EnderecoDaAplicacao);

                    processados++;
                    var divisao = (double)processados / total;
                    var procentagem = divisao * 100;
                    var ehValido = comunicadoFiscalizacaoBusiness.EhValido && comunicadoFiscalizacaoBusiness.Entidade != null;

                    if (!ehValido) mensagensErro = string.Join("<br>", comunicadoFiscalizacaoBusiness.ObterMensagens().Select(x => x.Texto));

                    if (comunicadoFiscalizacaoBusiness.Entidade == null) mensagensAviso = string.Join("<br>", comunicadoFiscalizacaoBusiness.ObterMensagens().Select(x => x.Texto));

                    gerarComunicadoHub.progressoGeracaoComunicado(vm.FichaVisitaID, irregularidade.IrregularidadeAtividadeID, ehValido ? comunicadoFiscalizacaoBusiness.Entidade.Protocolo?.NumeroProtocolo.FormatarProtocolo() : string.Empty, ehValido, mensagensErro, procentagem, mensagensAviso);
                }
            });

            return View("~/Views/Fiscalizacao/Comunicado/Gerar/_IrregularidadesFichaDeVisita.cshtml", vm.Irregularidades);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult PesquisarFichasDeVisitas(GerarComunicadoFiscalizacaoViewModel vm)
        {
            vm = vm ?? new GerarComunicadoFiscalizacaoViewModel();
            vm.Fichas = fichavisitaBusiness.ObterFichasDeVisitaConcluidasQuePodemGerarComunicado(vm.FiscalID);
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Fiscalizacao/Comunicado/Gerar/_FichasDeVisitas.cshtml", vm);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult ObterEnderecoResponsavel(string cep, int indice)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoComunicadoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.Indice = indice;
            return View("~/Views/Fiscalizacao/Comunicado/Endereco/_EnderecoResponsavelModal.cshtml", endereco);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult AdicionarEnderecoResponsavel(EnderecoComunicadoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (vm.MunicipioID.HasValue) vm.Municipio = municpioBusiness.Obter(vm.MunicipioID.Value);

            return View("~/Views/Fiscalizacao/Comunicado/Endereco/_EnderecoResponsavel.cshtml", vm);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult AdicionarCaixaPostalResponsavel(int indice, string cep, string caixaPostal)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoComunicadoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.Indice = indice;
            endereco.CaixaPostal = caixaPostal;
            return View("~/Views/Fiscalizacao/Comunicado/Endereco/_EnderecoCaixaPostalResponsavel.cshtml", endereco);
        }

        [PermissaoAcesso("Gerar", controller)]
        public JsonResult RedirecionarComunicado(int id)
        {
            return Json(irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterTodasQuePodemGerarComunicadoPorFichaDeVisita(id).Any() ? $"Gerar/{id}" : "Index#search", JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult ObterEnderecoDataEnvioPostagem(string cep)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoComunicadoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            var vm = new InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel
            {
                Cep = cep,
                EnderecoComunicado = endereco
            };
            return View("~/Views/Fiscalizacao/Comunicado/Endereco/_EnderecoPostagemComunicado.cshtml", vm);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult AdicionarCaixaPostalDataEnvioPostagem(string cep, string caixaPostal)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoComunicadoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.CaixaPostal = caixaPostal;

            var vm = new InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel
            {
                Cep = cep,
                CaixaPostal = caixaPostal,
                CadastrarCaixaPostal = true,
                EnderecoComunicado = endereco
            };
            return View("~/Views/Fiscalizacao/Comunicado/Endereco/_EnderecoPostagemComunicado.cshtml", vm);
        }
    }
}