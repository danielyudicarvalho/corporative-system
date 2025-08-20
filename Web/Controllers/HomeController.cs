namespace MVC.Controllers
{
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Cadastro.Noticia;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Diaria.DevolucaoValor;
    using Application.Interfaces.Modules.Diaria.PrestacaoConta;
    using Application.Interfaces.Modules.Eleicao;
    using Application.Interfaces.Modules.GestaoDocumento;
    using Application.ViewModel.Cadastro.Noticia;
    using Application.ViewModel.Diaria.Manutencao;
    using Application.ViewModel.Diaria.Manutencao.Solicitacao;
    using Application.ViewModel.Diaria.Solicitacao.Home;
    using Application.ViewModel.Home;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using Business.Logic.Administracao.Notificacao;
    using Business.Logic.Cadastro.RenovacaoTerco;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;

    [Authorize]
    public class HomeController : BaseController
    {
        private readonly CalendarioRenovacaoTercoBusiness _calendarioRenovacaoTercoBusiness;
        private readonly NotificacaoBusiness _notificacaoBusiness;
        private readonly IConsultaNoticiaHomeApplication _consultaNoticiaApp;
        private readonly ICalendarioEleitoralApplication _calendarioEleitoralApp;
        private readonly IConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication _consultaBeneficiarioAguardandoPrestarContasApp;
        private readonly IConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication _consultaBeneficiarioAguardandoDevolucaoValorApp;
        private readonly IConfiguracaoModuloApplication _configuracaoModuloApp;
        private readonly IGeDocApplication _geDocApp;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;
        private readonly IEmpresaSistemaApplication empresaSistemaApp;

        public HomeController(IConsultaNoticiaHomeApplication consultaNoticiaApp, ICalendarioEleitoralApplication calendarioEleitoralApp,
            IConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication consultaBeneficiarioAguardandoPrestarContasApp,
            IConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication consultaBeneficiarioAguardandoDevolucaoValorApp, IConfiguracaoModuloApplication configuracaoModuloApp,
            IGeDocApplication geDocApp, IPessoaFisicaApplication pessoaFisicaApp, IProfissionalSistemaApplication profissionalSistemaApp, IEmpresaSistemaApplication empresaSistemaApp)
        {
            _consultaNoticiaApp = consultaNoticiaApp;
            _calendarioEleitoralApp = calendarioEleitoralApp;
            _consultaBeneficiarioAguardandoPrestarContasApp = consultaBeneficiarioAguardandoPrestarContasApp;
            _consultaBeneficiarioAguardandoDevolucaoValorApp = consultaBeneficiarioAguardandoDevolucaoValorApp;
            _configuracaoModuloApp = configuracaoModuloApp;
            _geDocApp = geDocApp;
            this.pessoaFisicaApp = pessoaFisicaApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
            this.empresaSistemaApp = empresaSistemaApp;

            _notificacaoBusiness = new NotificacaoBusiness();
            _calendarioRenovacaoTercoBusiness = new CalendarioRenovacaoTercoBusiness();
        }

        public ActionResult Index()
        {
            var viewModel = new HomeViewModel { UsuarioLogado = UsuarioLogado };

            if (!UsuarioEstaLogado) return View(viewModel);

            if (UsuarioLogado.PerfilID == 0)
                return RedirectToAction("Login", "Autenticacao");            

            if (UsuarioLogado.EhProfissionalSistema)
            {
                ConfiguraPopUpDividaAnuidade();

                var podeRealizarSelecaoDoTitulo = _calendarioRenovacaoTercoBusiness.PodeRealizarSelecaoDoTitulo(UsuarioLogado.PessoaID);
                var podeRealizarSelecaoDaEntidadeClasse = _calendarioRenovacaoTercoBusiness.PodeRealizarSelecaoDaEntidadeClasse(UsuarioLogado.PessoaID);

                viewModel.Profissional = profissionalSistemaApp.ObterParaVisualizarNaHome(UsuarioLogado.PessoaID);
                viewModel.PodeRealizarOpcaoRenovacaoTerco = podeRealizarSelecaoDoTitulo || podeRealizarSelecaoDaEntidadeClasse;
                viewModel.PodeRealizarOpcaoLocalVotacao = _calendarioEleitoralApp.ExisteCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral.OPÇÃO_DO_LOCAL_DE_VOTAÇÃO);
            }
            else if (UsuarioLogado.EhFuncionarioDoCrea)
                viewModel.Aniversariantes = pessoaFisicaApp.ObterAniverssariantesDoMes().ToList();

            if (UsuarioLogado.EhEmpresaSistema)
                viewModel.Empresa = empresaSistemaApp.ObterParaVisualizarHome(UsuarioLogado.PessoaJuridicaID ?? 0);

            viewModel.NoticiaViewModel = _consultaNoticiaApp.ConsultarPaginacao(viewModel.NoticiaViewModel, UsuarioLogado);
            viewModel.ProcedimentosOuManuais = _geDocApp.ObterDocumentosAcessoRapido(UsuarioLogado);
            return View(viewModel);
        }

        public ActionResult ConsultaNoticiaPaginacao(ConsultaNoticiaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _consultaNoticiaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            return PartialView("~/Views/Home/ConteudoIndex/_MuralNoticias.cshtml", viewModel);
        }

        public ActionResult Padroes()
        {
            return View();
        }

        [ChildActionOnly]
        public PartialViewResult DiariaPrestacaoContas()
        {
            if (!UsuarioEstaLogado) return null;

            var viewModelConsultaAguardandoPrestarContas = new ConsultaDiariaSolicitacaoViewModel();
            viewModelConsultaAguardandoPrestarContas = _consultaBeneficiarioAguardandoPrestarContasApp.ConsultarPaginacao(viewModelConsultaAguardandoPrestarContas, UsuarioLogado);

            var viewModelConsultaAguardandoDevolucaoValores = new ConsultaDiariaSolicitacaoViewModel();
            viewModelConsultaAguardandoDevolucaoValores = _consultaBeneficiarioAguardandoDevolucaoValorApp.ConsultarPaginacao(viewModelConsultaAguardandoDevolucaoValores, UsuarioLogado);

            var configuracoesModuloDiaria = _configuracaoModuloApp.ObterConfiguracoesAtivasPorModulo(EModulo.Diária);
            var viewModel = new ConsultaSolicitacaoDiariaHomeViewModel
            {
                SolicitacoesAguardandoPrestacaoContas = viewModelConsultaAguardandoPrestarContas.Solicitacoes ?? new List<ResultadoConsultaDiariaSolicitacaoViewModel>(),
                SolicitacoesAguardandoDevolucaoValores = viewModelConsultaAguardandoDevolucaoValores.Solicitacoes ?? new List<ResultadoConsultaDiariaSolicitacaoViewModel>(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina("DiariaSolicitacao"),
                QtdLimiteParaPrestacaoConta = configuracoesModuloDiaria.FirstOrDefault(c => c.TipoValorID == ETipoConfiguracaoModulo.Quantidade_dias_sem_realizar_prestação_de_contas)?.Inteiro,
                QtdLimiteParaDevolucaoValor = configuracoesModuloDiaria.FirstOrDefault(c => c.TipoValorID == ETipoConfiguracaoModulo.Quantidade_dias_sem_realizar_devolução_valores)?.Inteiro
            };
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DiariaPrestacaoConta"));
            return PartialView("~/Views/Home/ConteudoIndex/Diaria/_Diarias.cshtml", viewModel);
        }

        [ChildActionOnly]
        public PartialViewResult NotificacaoMensagem()
        {
            if (UsuarioEstaLogado)
            {
                UsuarioLogado.Notificacao = UsuarioLogado.Notificacao ?? new Notificacao();
                UsuarioLogado.Notificacao.Notificacoes = _notificacaoBusiness.Obter(UsuarioLogado.UsuarioID, UsuarioLogado.PerfilID);
                UsuarioLogado.Notificacao.NotificacoesNaoLidas = UsuarioLogado.Notificacao.Notificacoes.Where(x => x.NotificacoesLidas.All(y => y.UsuarioID != UsuarioLogado.UsuarioID));
                UsuarioLogado.Notificacao.QtdNotificacoesMensagemNovas = UsuarioLogado.Notificacao.NotificacoesNaoLidas.Count();
            }

            return PartialView("_NotificacaoMensagem", UsuarioEstaLogado ? UsuarioLogado.Notificacao : null);
        }

        [ChildActionOnly]
        public PartialViewResult NotificacaoMensagemBootstrap5()
        {
            if (UsuarioEstaLogado)
            {
                UsuarioLogado.Notificacao = UsuarioLogado.Notificacao ?? new Notificacao();
                UsuarioLogado.Notificacao.Notificacoes = _notificacaoBusiness.Obter(UsuarioLogado.UsuarioID, UsuarioLogado.PerfilID);
                UsuarioLogado.Notificacao.NotificacoesNaoLidas = UsuarioLogado.Notificacao.Notificacoes.Where(x => x.NotificacoesLidas.All(y => y.UsuarioID != UsuarioLogado.UsuarioID));
                UsuarioLogado.Notificacao.QtdNotificacoesMensagemNovas = UsuarioLogado.Notificacao.NotificacoesNaoLidas.Count();
            }

            return PartialView("_NotificacaoMensagemBootstrap5", UsuarioEstaLogado ? UsuarioLogado.Notificacao : null);
        }

        public ActionResult ImprimirDocumentoAssinadoComToken(string documentoBase64)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfDocumentoAssinadoComToken", new { documentoBase64 })));
        }

        public ActionResult ImprimirPdfDocumentoAssinadoComToken(string documentoBase64)
        {
            return File(Convert.FromBase64String(documentoBase64), "application/pdf");
        }

        [ValidateInput(false)]
        public ActionResult ImprimirDocumentoSomenteTexto(string texto)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirDocumentoTexto", "Home", new { texto })));
        }

        [ValidateInput(false)]
        public ActionResult ImprimirDocumentoTexto(string texto)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "RelatorioSomenteTexto"
            };
            relatorio.AdicionarParametro("Texto", texto);

            return new EmitirRelatorio(relatorio);
        }


        private void ConfiguraPopUpDividaAnuidade() 
        {            
            if (UsuarioLogado.EstaEmDiaComAnuidade) return;

            var nomeCookie = $"PopupAnuidadeExibido{UsuarioLogado.UsuarioID}";

            var cookie = Request.Cookies[nomeCookie];
            bool exibirPopup = cookie == null;
            if (exibirPopup)
            {
                var novoCookie = new HttpCookie(nomeCookie, "true");
                novoCookie.Expires = DateTime.Now.AddHours(DateTime.Today.AddDays(1).Subtract(DateTime.Now).TotalHours); 
                novoCookie.HttpOnly = true; 
                Response.Cookies.Add(novoCookie);
            }

            ViewBag.ExibirPopupAnuidade = exibirPopup;
        }
    }
}