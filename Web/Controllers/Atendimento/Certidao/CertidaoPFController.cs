namespace MVC.Controllers.Atendimento.Certidao
{
    using System;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Atendimento.Certidao.PF;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Atendimento.Certidao.PF;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System.Web.Mvc;
    public partial class CertidaoPFController : BaseController
    {
        private const string controller = "CertidaoPF";
        private readonly IConsultaCertidaoPessoaFisicaApplication _consultaCertidaoPessoaFisicaApp;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IArtApplication _artApp;
        private readonly ICertidaoPessoaFisicaApplication _certidaoPessoaFisicaApp;
        private readonly IArtSistemaLegadoApplication artLegadoApp;

        public CertidaoPFController(IConsultaCertidaoPessoaFisicaApplication consultaCertidaoPessoaFisicaApp, IProfissionalSistemaApplication profissionalSistemaApp, IArtApplication artApp,
            ICertidaoPessoaFisicaApplication certidaoPessoaFisicaApp, IArtSistemaLegadoApplication artLegadoApp)
        {
            _consultaCertidaoPessoaFisicaApp = consultaCertidaoPessoaFisicaApp;
            _profissionalSistemaApp = profissionalSistemaApp;
            _artApp = artApp;
            _certidaoPessoaFisicaApp = certidaoPessoaFisicaApp;
            this.artLegadoApp = artLegadoApp;
        }

        [HttpGet, PermissaoAcesso("Nova", controller)]
        public ActionResult Nova()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new NovaCertidaoPFViewModel { UsuarioLogado = UsuarioLogado };
            if (UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && UsuarioLogado.UsuarioLogadoEhProfissionalRegistrado)
            {
                var profissionalSistemaViewModel = _profissionalSistemaApp.ObterProfissionalValidoPorCpfParaEmissaoDeCertidao(UsuarioLogado.CPF);
                if (!profissionalSistemaViewModel.EhValido)
                {
                    EmiteMensagem(profissionalSistemaViewModel.ObterMensagens());
                    return RedirectToAction("Index");
                }
            }

            viewModel.ConfigurarParaEmitir((ETipoCertidaoPFConsulta)TipoCertidao);
            return View("~/Views/Atendimento/Certidao/PF/Nova.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Nova", controller)]
        public ActionResult Nova(NovaCertidaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ProfissionalID = viewModel.PessoaID;
            TipoCertidao = (ETipoCertidaoPF)viewModel.TipoCertidaoPFValorID;
            switch (viewModel.TipoCertidaoPFValorID)
            {
                case ETipoCertidaoPFConsulta.Georreferenciamento:
                case ETipoCertidaoPFConsulta.Registro_de_Pessoa_Física:
                    var certidaoPessoaFisicaViewModel = EmitirCertidao(viewModel);
                    if (certidaoPessoaFisicaViewModel.EhValido) return RedirectToAction("Index");
                    break;
                case ETipoCertidaoPFConsulta.Acervo_Técnico_sem_registro:
                    return RedirectToAction("Cat");
            }

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.ConfigurarParaEmitir((ETipoCertidaoPFConsulta)TipoCertidao);
            return View("~/Views/Atendimento/Certidao/PF/Nova.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Nova", controller)]
        public ActionResult PesquisarSolicitante(NovaCertidaoPFViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var profissionalSistemaViewModel = _profissionalSistemaApp.ObterProfissionalValidoPorCpfParaEmissaoDeCertidao(vm.CpfCnpj);
            if (profissionalSistemaViewModel.EhValido) vm = Mapper.Map<NovaCertidaoPFViewModel>(profissionalSistemaViewModel);
            EmiteMensagem(profissionalSistemaViewModel.ObterMensagens());
            return PartialView("~/Views/Atendimento/Certidao/PF/_ResultadoSolicitante.cshtml", vm);
        }

        [HttpGet, PermissaoAcesso("Nova", controller)]
        public ActionResult Cat()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new NovaCertidaoPFViewModel();
            viewModel.ConfigurarParaEmitirCat((ETipoCertidaoPFConsulta)TipoCertidao, _artApp.ObterArtsBaixadasParaEmissaoCat(ProfissionalID), _profissionalSistemaApp.ObterConvertendoEmViewModel(ProfissionalID));
            viewModel.ArtsLegado = artLegadoApp.ObterArtsBaixadasParaEmissaoCatPorCpfDoProfissional(viewModel.CpfCnpj);
            TipoCertidao = (ETipoCertidaoPF)viewModel.TipoCertidaoPFValorID;
            ProfissionalID = viewModel.PessoaID;
            return View("~/Views/Atendimento/Certidao/PF/Cat.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Nova", controller)]
        public ActionResult Cat(NovaCertidaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var certidaoPessoaFisicaViewModel = EmitirCertidao(viewModel);
            if (certidaoPessoaFisicaViewModel.EhValido) return RedirectToAction("Index");

            viewModel.ConfigurarParaEmitirCat(viewModel.TipoCertidaoPFValorID, _artApp.ObterArtsBaixadasParaEmissaoCat(viewModel.PessoaID), _profissionalSistemaApp.ObterConvertendoEmViewModel(viewModel.PessoaID));
            viewModel.ArtsLegado = artLegadoApp.ObterArtsBaixadasParaEmissaoCatPorCpfDoProfissional(viewModel.CpfCnpj);
            TipoCertidao = (ETipoCertidaoPF)viewModel.TipoCertidaoPFValorID;
            ProfissionalID = viewModel.PessoaID;
            return View("~/Views/Atendimento/Certidao/PF/Cat.cshtml", viewModel);
        }

        [PermissaoAcesso("InformarIntervaloSelos", controller)]
        public ActionResult InformarIntervaloSelos(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _certidaoPessoaFisicaApp.ObterParaInformarIntervaloSelos(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel.UltimoIntervaloDeSelo = _certidaoPessoaFisicaApp.ObterMaiorIntervaloDeSeloFisico();
            return View("~/Views/Atendimento/Certidao/PF/InformarIntervaloSelos.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InformarIntervaloSelos", controller)]
        public ActionResult InformarIntervaloSelos(CertidaoComRegistroAtestadoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _certidaoPessoaFisicaApp.InformarIntervaloSelos(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel.UltimoIntervaloDeSelo = _certidaoPessoaFisicaApp.ObterMaiorIntervaloDeSeloFisico();
            return View("~/Views/Atendimento/Certidao/PF/InformarIntervaloSelos.cshtml", viewModel);
        }


        [PermissaoAcesso("SalvarPdfCatDigital", controller)]
        public ActionResult InformarDocumentoAtestadoCat(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _certidaoPessoaFisicaApp.ObterParaInformarDocumentoAtestadoCat(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }
            return View("~/Views/Atendimento/Certidao/PF/Digital/DocumentoAtestado.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("SalvarPdfCatDigital", controller)]
        public ActionResult InformarDocumentoAtestadoCat(InformarDocumentoAtestadoCATViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _certidaoPessoaFisicaApp.InformarDocumentoAtestadoCat(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if(viewModel.EhValido)
                return RedirectToAction("ObterSalvarPdfCatDigital", new {id = viewModel.CertidaoPessoaFisicaID});

            return View("~/Views/Atendimento/Certidao/PF/Digital/DocumentoAtestado.cshtml", viewModel);
        }


        [PermissaoAcesso("SalvarPdfCatDigital", controller)]
        public ActionResult ObterSalvarPdfCatDigital(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _certidaoPessoaFisicaApp.ObterSalvarPdfCatDigital(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }
            return View("~/Views/Atendimento/Certidao/PF/Digital/PdfCat.cshtml", viewModel);
        }


        [PermissaoAcesso("SalvarPdfCatDigital", controller)]
        public ActionResult SalvarPdfCatDigital(int id, Guid numero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var doc = new DocumentoPdf
                {
                    Arquivo = new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorioAcervoTecnicoComRegistro(numero.ToString(), WebConfig.EnderecoDaAplicacao)).ObtemRelatorioBinario(),
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                    Data = DateTime.Now
                };

            var viewModel = _certidaoPessoaFisicaApp.SalvarPdfCatDigital(id,doc,WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            
            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Atendimento/Certidao/PF/Digital/_PdfCat.cshtml", viewModel);
        }

        [PermissaoAcesso("SubstituirCatDigital", controller)]
        public ActionResult SubstituirCatDigital(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var resultado = _certidaoPessoaFisicaApp.SubstituirCatDigital(id, UsuarioLogado);

            EmiteMensagem(resultado.ObterMensagens());

            var viewModel = new ConsultaCertidaoPFViewModel
            {
                CertidaoPessoaFisicaID = id,
                UsuarioLogado = UsuarioLogado
            };

            viewModel = _consultaCertidaoPessoaFisicaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Atendimento/Certidao/PF/_ResultadoPesquisaMnt.cshtml", viewModel);

        }

        [HttpPost, PermissaoAcesso("EnviarEmailNotificadorCat", controller)]
        public ActionResult EnviarEmailNotificadorCat(int id, ConsultaCertidaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var  retornoViewModel = _certidaoPessoaFisicaApp.EnviarEmailNotificadorCat(id, UsuarioLogado);

            EmiteMensagem(retornoViewModel.ObterMensagens());

            PesquisarCertidao(viewModel);

            return PartialView("~/Views/Atendimento/Certidao/PF/_ResultadoPesquisaMnt.cshtml", viewModel);
        }


        private NovaCertidaoPFViewModel EmitirCertidao(NovaCertidaoPFViewModel viewModel)
        {
            var certidaoPessoaFisicaViewModel = _certidaoPessoaFisicaApp.Nova(viewModel, UsuarioLogado);
            EmiteMensagem(certidaoPessoaFisicaViewModel.ObterMensagens());
            if (certidaoPessoaFisicaViewModel.EhValido)
            {
                TempData["NumeroCertidaoPessoaFisicaEmitirCertidao"] = certidaoPessoaFisicaViewModel.Numero.ToString();
                TempData["TipoCertidaoPFEmitirCertidao"] = (int)certidaoPessoaFisicaViewModel.TipoCertidaoPFValorID.Value;
            }

            return certidaoPessoaFisicaViewModel;
        }
        private ETipoCertidaoPF TipoCertidao
        {
            get
            {
                var anx = TempData["TipoCertidaoPFValorIDEmitirCertidao"];
                return (ETipoCertidaoPF)(anx != null ? TempData["TipoCertidaoPFValorIDEmitirCertidao"] : 0);
            }
            set { TempData["TipoCertidaoPFValorIDEmitirCertidao"] = value; }
        }
        private int ProfissionalID
        {
            get
            {
                var anx = TempData["ProfissionalIDEmitirCertidao"];
                return (int)(anx != null ? TempData["ProfissionalIDEmitirCertidao"] : 0);
            }
            set { TempData["ProfissionalIDEmitirCertidao"] = value; }
        }
    }
}