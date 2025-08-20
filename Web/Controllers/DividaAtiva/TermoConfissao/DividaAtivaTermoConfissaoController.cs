namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.DividaAtiva.TermoConfissao;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Application.Interfaces.Modules.DividaAtiva.TermoConfissao.Manutencao;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.Interfaces.Modules.GestaoPessoal.Colaborador;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.Interfaces.Modules.SistemaLegado.Financeiro;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaTermoConfissaoController : BaseController
    {
        private const string controller = "DividaAtivaTermoConfissao";
        private const string controllerDividaAtivaAdministrativa = "DividaAtivaAdministrativa";
        private const string controllerDividaAtivaExecutiva = "DividaAtivaExecutiva";
        private const string processoAdministrativoController = "ProcessoAdministrativo";
        private readonly IConsultaDividaAtivaTermoConfissaoApplication consultaDividaAtivaTermoConfissaoApp;
        private readonly IDividaAtivaTermoConfissaoApplication dividaAtivaTermoConfissaoApp;
        private readonly IBoletoApplication boletoApp;
        private readonly IConsultaInteressadoDividaAtivaTermoConfissaoApplication consultaInteressadoDividaAtivaTermoConfissaoApp;
        private readonly IUsuarioApplication usuarioApp;
        private readonly IColaboradorApplication colaboradorApp;
        private readonly IBoletoSistemaLegadoApplication boletoSistemaLegadoApp;
        private readonly IProcessoAdmLogGeracaoPdfApplication processoAdmLogGeracaoPdfApp;
        private readonly IAnexoApplication anexoApp;
        private readonly ICalendarioApplication calendarioApp;

        public DividaAtivaTermoConfissaoController(IBoletoApplication boletoApp, IConsultaDividaAtivaTermoConfissaoApplication consultaDividaAtivaTermoConfissaoApp,
            IDividaAtivaTermoConfissaoApplication dividaAtivaTermoConfissaoApp, IConsultaInteressadoDividaAtivaTermoConfissaoApplication consultaInteressadoDividaAtivaTermoConfissaoApp,
            IUsuarioApplication usuarioApp, IColaboradorApplication colaboradorApp, IBoletoSistemaLegadoApplication boletoSistemaLegadoApp, IProcessoAdmLogGeracaoPdfApplication processoAdmLogGeracaoPdfApp,
            IAnexoApplication anexoApp, ICalendarioApplication calendarioApp)
        {
            this.consultaDividaAtivaTermoConfissaoApp = consultaDividaAtivaTermoConfissaoApp;
            this.dividaAtivaTermoConfissaoApp = dividaAtivaTermoConfissaoApp;
            this.boletoApp = boletoApp;
            this.consultaInteressadoDividaAtivaTermoConfissaoApp = consultaInteressadoDividaAtivaTermoConfissaoApp;
            this.usuarioApp = usuarioApp;
            this.colaboradorApp = colaboradorApp;
            this.boletoSistemaLegadoApp = boletoSistemaLegadoApp;
            this.processoAdmLogGeracaoPdfApp = processoAdmLogGeracaoPdfApp;
            this.anexoApp = anexoApp;
            this.calendarioApp = calendarioApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id, true);
            if (viewModel.EhValido) return View("~/Views/DividaAtiva/TermoConfissao/Visualizar/Visualizar.cshtml", viewModel);

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            dividaAtivaTermoConfissaoApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(dividaAtivaTermoConfissaoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/TermoConfissao/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id));
        }

        [PermissaoAcesso("Rescindir", controller)]
        public ActionResult Rescindir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            dividaAtivaTermoConfissaoApp.Rescindir(id, UsuarioLogado);
            EmiteMensagem(dividaAtivaTermoConfissaoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/TermoConfissao/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id));
        }

        [PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarInteressado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararVisualizacao(id, true);
            if (viewModel == null) return RedirectToAction("ConsultaInteressado");

            return View("~/Views/DividaAtiva/TermoConfissao/Visualizar/Interessado/Visualizar.cshtml", viewModel);
        }

        private VisualizarDividaAtivaTermoConfissaoViewModel PrepararVisualizacao(int id, bool actionEhDaVisualizacao = false)
        {
            var viewModel = dividaAtivaTermoConfissaoApp.ObterParaVisualizar(id, UsuarioLogado);
            if (!viewModel.EhValido && actionEhDaVisualizacao) EmiteMensagem(viewModel.ObterMensagens());

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaAtivaAdministrativa));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(controllerDividaAtivaExecutiva));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina(processoAdministrativoController));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Boleto"));
            return viewModel;
        }
    }
}