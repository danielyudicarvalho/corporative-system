namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.Relatorios;
    using Application.Interfaces.Modules.Cadastro.Judicial;
    using Application.Interfaces.Modules.DividaAtiva.Executiva;
    using Application.Interfaces.Modules.DividaAtiva.Executiva.Manutencao;
    using Application.Interfaces.Modules.DividaAtiva.MemoriaCalculo;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.GestaoPessoal.Colaborador;
    using Application.Interfaces.Modules.Processo;
    using Application.ViewModel.DividaAtiva.Executiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaExecutivaController : BaseController
    {
        private const string controller = "DividaAtivaExecutiva";
        private const string controllerDividaAtivaAdministrativa = "DividaAtivaAdministrativa";
        private const string controllerDividaAtivaTermoConfissao = "DividaAtivaTermoConfissao";
        private readonly IConsultaDividaAtivaExecutivaApplication _consultaApp;
        private readonly IDividaAtivaCobrancaExecucaoFiscalApplication _cobrancaExecucaoFiscalApp;
        private readonly IOrgaoJulgadorApplication _orgaoJulgadorApp;
        private readonly IConsultaInteressadoDividaAtivaExecutivaApplication _consultaInteressadoDividaAtivaExecutivaApp;
        private readonly IConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication _consultaExecutadosParaEnvioDividaAtivaExecutivaApp;
        private readonly IColaboradorApplication _colaboradorApp;
        private readonly IExecucaoFiscalAcompanhamentoTipoApplication _execucaoFiscalAcompanhamentoTipoApp;
        private readonly IProcessoMotivoApplication _processoMotivoApp;
        private readonly ICriterioCobrancaApplication _criterioCobrancaApp;
        private readonly IDividaAtivaMemoriaCalculoApplication _memoriaCalculoApp;

        public DividaAtivaExecutivaController(IConsultaDividaAtivaExecutivaApplication consultaApp, IDividaAtivaCobrancaExecucaoFiscalApplication cobrancaExecucaoFiscalApp,
            IOrgaoJulgadorApplication orgaoJulgadorApp, IConsultaInteressadoDividaAtivaExecutivaApplication consultaInteressadoDividaAtivaExecutivaApp,
            IConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication consultaExecutadosParaEnvioDividaAtivaExecutivaApp, IColaboradorApplication colaboradorApp,
            IExecucaoFiscalAcompanhamentoTipoApplication execucaoFiscalAcompanhamentoTipoApp, IProcessoMotivoApplication processoMotivoApp,
            ICriterioCobrancaApplication criterioCobrancaApp, IDividaAtivaMemoriaCalculoApplication memoriaCalculoApp)
        {
            _consultaApp = consultaApp;
            _cobrancaExecucaoFiscalApp = cobrancaExecucaoFiscalApp;
            _orgaoJulgadorApp = orgaoJulgadorApp;
            _consultaInteressadoDividaAtivaExecutivaApp = consultaInteressadoDividaAtivaExecutivaApp;
            _consultaExecutadosParaEnvioDividaAtivaExecutivaApp = consultaExecutadosParaEnvioDividaAtivaExecutivaApp;
            _colaboradorApp = colaboradorApp;
            _execucaoFiscalAcompanhamentoTipoApp = execucaoFiscalAcompanhamentoTipoApp;
            _processoMotivoApp = processoMotivoApp;
            _criterioCobrancaApp = criterioCobrancaApp;
            _memoriaCalculoApp = memoriaCalculoApp;
        }

        [HttpGet, PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id, true);
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/DividaAtiva/Executiva/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarInteressado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id, true);
            if (!viewModel.EhValido) return RedirectToAction("ConsultaInteressado");

            return View("~/Views/DividaAtiva/Executiva/Visualizar/Interessado/Visualizar.cshtml", viewModel);
        }

        [Authorize]
        public ActionResult ImprimirMemoriaCalculo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfMemoriaCalculo", new { id })));
        }

        [Authorize]
        public ActionResult ImprimirPdfMemoriaCalculo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return new EmitirRelatorio(_memoriaCalculoApp.EmitirRelatorio(id));
        }

        private VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel PrepararVisualizacao(int id, bool actionEhDaVisualizacao = false)
        {
            var viewModel = _cobrancaExecucaoFiscalApp.ObterParaVisualizar(id);
            if (!viewModel.EhValido && actionEhDaVisualizacao) EmiteMensagem(viewModel.ObterMensagens());

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaAtivaTermoConfissao));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaAtivaAdministrativa));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Boleto"));
            return viewModel;
        }
    }
}