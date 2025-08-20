namespace MVC.Controllers.Fiscalizacao.Denuncia
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Fiscalizacao.Denuncia;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Business.Logic.Fiscalizacao.Denuncia;
    using Commons.Util;
    using Controllers.Cadastro.Componentes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DenunciaFiscalizacaoController : BaseController
    {
        private const string controller = "DenunciaFiscalizacao";
        private readonly DenunciaFiscalizacaoBusiness business;
        private readonly AnexoBusiness anexoBusiness;
        private readonly PessoaAreaBusiness pessoaAreaBusiness;
        private readonly PessoaFisicaBusiness pessoaFisicaBusiness;
        private readonly MotivoFiscalizacaoBusiness motivoFiscalizacaoBusiness;
        private readonly IMunicipioApplication municipioApp;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;

        public DenunciaFiscalizacaoController(IMunicipioApplication municipioApp, IPessoaFisicaApplication pessoaFisicaApp)
        {
            this.municipioApp = municipioApp;
            this.pessoaFisicaApp = pessoaFisicaApp;
            business = new DenunciaFiscalizacaoBusiness();
            anexoBusiness = new AnexoBusiness();
            pessoaAreaBusiness = new PessoaAreaBusiness();
            pessoaFisicaBusiness = new PessoaFisicaBusiness();
            motivoFiscalizacaoBusiness = new MotivoFiscalizacaoBusiness();
        }

        [AllowAnonymous]
        public ActionResult Inserir()
        {
            Anexos = null;
            var vm = new DenunciaFiscalizacaoViewModel
            {
                UsuarioLogado = UsuarioLogado,
                NomeDenunciante = UsuarioLogado?.Nome,
                CPFDenunciante = UsuarioLogado?.CPF,
                EmailDenunciante = UsuarioLogado?.Email
            };

            return View("~/Views/Fiscalizacao/Denuncia/Inserir/Inserir.cshtml", vm);
        }

        [AllowAnonymous, HttpPost, ValidateInput(false)]
        public ActionResult Inserir(DenunciaFiscalizacaoViewModel vm)
        {
            if (!UsuarioEstaLogado)
                business.ValidarCaptcha(ValorCaptcha, vm.ValorCaptcha);

            if (business.EhValido)
            {
                business.EnviarEmailNotificador = EnviarEmailNotificador;
                business.UsuarioLogado = UsuarioLogado;
                business.Entidade = Mapper.Map<DenunciaFiscalizacao>(vm);
                business.Entidade.Anexos = Anexos;
                business.Inserir(WebConfig.NomeDoBancoArquivoAtivo, anexoBusiness, ObterIP());
            }

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                Anexos = null;
                if (UsuarioEstaLogado) return RedirectToAction("Index");

                return View("~/Views/Fiscalizacao/Denuncia/Inserir/_MostrarProcoloERedirecionar.cshtml", new VisualizarDenunciaFiscalizacaoViewModel { Denuncia = business.Entidade });
            }

            vm.UsuarioLogado = UsuarioLogado;
            vm.Anexos = Anexos;
            MontarEndereco(vm);
            return View("~/Views/Fiscalizacao/Denuncia/Inserir/Inserir.cshtml", vm);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult UploadAnexoNovaDenuncia()
        {
            Anexos = Anexos ?? new List<Anexo>();

            if (Request.Files?.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var arquivo = Request.Files[i];
                    if (arquivo != null && arquivo.ContentLength > 0)
                    {
                        using (var inputStream = arquivo.InputStream)
                        {
                            var memoryStream = inputStream as MemoryStream;
                            if (memoryStream == null)
                            {
                                memoryStream = new MemoryStream();
                                inputStream.CopyTo(memoryStream);
                            }
                            var nomes = arquivo.FileName.Split('\\');
                            Anexos.Add(new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                        }
                    }
                }
            }

            AdicionarMensagem("Anexo(s) adicionado(s) com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return View("~/Views/Fiscalizacao/Denuncia/Inserir/_Anexos.cshtml", Anexos);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult RemoverAnexoNovaDenuncia(int id)
        {
            var anexo = Anexos.ElementAtOrDefault(id);
            if (anexo != null)
            {
                Anexos.Remove(anexo);
                AdicionarMensagem($"Anexo {anexo.NomeAnexo} removido com sucesso!", ETipoMensagem.SUCESSO);
                EmiteMensagem();
            }

            return View("~/Views/Fiscalizacao/Denuncia/Inserir/_Anexos.cshtml", Anexos);
        }

        [AllowAnonymous]
        public ActionResult ObterEnderecoLocalDenuncia(string cep)
        {
            var vm = new DenunciaFiscalizacaoViewModel { Cep = cep };
            MontarEndereco(vm);

            return View("~/Views/Fiscalizacao/Denuncia/Inserir/_Endereco.cshtml", vm);
        }

        [PermissaoAcesso("Distribuir", controller)]
        public ActionResult Distribuir(int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            if (!business.PodeDistribuir(id))
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", new { id = id });
            }

            var vm = new DistribuirDenunciaFiscalizacaoViewModel
            {
                DenunciaFiscalizacaoID = id,
                Denuncia = business.Entidade,
                Fiscais = pessoaAreaBusiness.ObterAgentesFiscaisAtivos().AsEnumerable().Select(pa => pa.Pessoa as PessoaFisica).Distinct()
            };

            return View("~/Views/Fiscalizacao/Denuncia/Distribuir.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Distribuir", controller)]
        public ActionResult Distribuir(DistribuirDenunciaFiscalizacaoViewModel vm)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<DenunciaFiscalizacao>(vm);

            if (vm.FiscalPessoaID.HasValue)
                business.Entidade.Fiscal = pessoaFisicaBusiness.Obter(vm.FiscalPessoaID.Value) as PessoaFisica;

            business.Distribuir();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Visualizar", new { id = vm.DenunciaFiscalizacaoID });

            business.Obter(vm.DenunciaFiscalizacaoID);
            vm.Denuncia = business.Entidade;
            vm.Fiscais = pessoaAreaBusiness.ObterAgentesFiscaisAtivos().AsEnumerable().Select(pa => pa.Pessoa as PessoaFisica).Distinct();
            return View("~/Views/Fiscalizacao/Denuncia/Distribuir.cshtml", vm);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterVisualizar(id);

            if (business.Entidade == null) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.Entidade.Anexos = anexoBusiness.ObterAnexosSemArquivo(id, typeof(DenunciaFiscalizacao).FullName).ToList();
            var vm = new VisualizarDenunciaFiscalizacaoViewModel
            {
                Denuncia = business.Entidade,
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };
            vm.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("FichaVisita"));
            return View("~/Views/Fiscalizacao/Denuncia/Visualizar/Visualizar.cshtml", vm);
        }

        private List<Anexo> Anexos
        {
            get
            {
                var lista = Session[$"AnexosInserirDenunciaFiscalizacao{UsuarioLogado?.UsuarioID}"] as List<Anexo>;
                if (lista == null)
                {
                    lista = new List<Anexo>();
                    Session[$"AnexosInserirDenunciaFiscalizacao{UsuarioLogado?.UsuarioID}"] = lista;
                }

                return lista;
            }
            set { Session[$"AnexosInserirDenunciaFiscalizacao{UsuarioLogado?.UsuarioID}"] = value; }
        }
        private void MontarEndereco(DenunciaFiscalizacaoViewModel vm)
        {
            var endereco = vm.EnderecoLocalDenuncia;
            vm.EnderecoLocalDenuncia = Mapper.Map<EnderecoFiscalizacaoViewModel>(new EnderecoController().ObterEnderecoViewModel(vm.Cep));

            if (endereco == null) return;

            vm.EnderecoLocalDenuncia.Numero = endereco.Numero;
            vm.EnderecoLocalDenuncia.Complemento = endereco.Complemento;
            vm.EnderecoLocalDenuncia.Bairro = endereco.Bairro;
            vm.EnderecoLocalDenuncia.Logradouro = endereco.Logradouro;
            vm.EnderecoLocalDenuncia.MunicipioNome = endereco.MunicipioNome;
            vm.EnderecoLocalDenuncia.MunicipioID = endereco.MunicipioID;

            if (endereco.UnidadeFederativaID.HasValue)
                vm.EnderecoLocalDenuncia.Municipios = municipioApp.ObterPorUF(endereco.UnidadeFederativaID.Descricao());

            vm.EnderecoLocalDenuncia.UnidadeFederativaID = endereco.UnidadeFederativaID;
        }

        private List<SelectListItem> ObterMotivosAtivos(ETipoMotivoFiscalizacao tipo)
        {
            return motivoFiscalizacaoBusiness.ObterAtivos(tipo)
                                             .Select(x => new SelectListItem
                                             {
                                                 Text = x.Descricao.ToUpper(),
                                                 Value = x.MotivoFiscalizacaoID.ToString()
                                             }).ToList();
        }

        [PermissaoAcesso("AnalisarDenuncia", controller)]
        public ActionResult AnalisarDenuncia(int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            if (!business.PodeAnalisarDenuncia(id))
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", "DenunciaFiscalizacao", new { id = id });
            }

            var vm = new AnalisarViewModel
            {
                DenunciaFiscalizacaoID = business.Entidade.DenunciaFiscalizacaoID,
                DenunciaFiscalizacao = business.Entidade,
                Motivos = ObterMotivosAtivos(ETipoMotivoFiscalizacao.Denúncia________Análise)
            };

            return View("~/Views/Fiscalizacao/Denuncia/Analisar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("AnalisarDenuncia", controller), ValidateInput(false)]
        public ActionResult AnalisarDenuncia(AnalisarViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.EnviarEmailNotificador = EnviarEmailNotificador;
            business.Entidade = Mapper.Map<DenunciaFiscalizacao>(viewModel);
            business.AnalisarDenuncia(Configuracao.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();
            viewModel.DenunciaFiscalizacao = business.Entidade;

            if (!business.EhValido)
            {
                viewModel.Motivos = ObterMotivosAtivos(ETipoMotivoFiscalizacao.Denúncia________Análise);
                return View("~/Views/Fiscalizacao/Denuncia/Analisar.cshtml", viewModel);
            }

            return RedirectToAction("Visualizar", "DenunciaFiscalizacao", new { id = business.Entidade.DenunciaFiscalizacaoID });
        }

        [PermissaoAcesso("ApontarDenuncia", controller)]
        public ActionResult ApontarDenuncia(int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            if (!business.PodeApontar(id))
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Visualizar", "DenunciaFiscalizacao", new { id = id });
            }

            var vm = new ApontarDenunciaFiscalizacaoViewModel
            {
                DenunciaFiscalizacaoID = business.Entidade.DenunciaFiscalizacaoID,
                DenunciaFiscalizacao = business.Entidade
            };

            return View("~/Views/Fiscalizacao/Denuncia/Apontar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("ApontarDenuncia", controller), ValidateInput(false)]
        public ActionResult ApontarDenuncia(ApontarDenunciaFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.ApontarDenunciaFiscalizacao = Mapper.Map<ApontarDenunciaFiscalizacao>(viewModel);
            business.Apontar();
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();

            if (!business.EhValido)
            {
                viewModel.DenunciaFiscalizacao = business.Entidade;
                return View("~/Views/Fiscalizacao/Denuncia/Apontar.cshtml", viewModel);
            }

            return RedirectToAction("Visualizar", "DenunciaFiscalizacao", new { id = business.Entidade.DenunciaFiscalizacaoID });
        }
    }
}