namespace MVC.Controllers.Anuidade.Cobranca
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Anuidade.Cobranca;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Processo;
    using Application.ViewModel.Anuidade.Cobranca.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController : BaseController
    {
        private const string controller = "AnuidadeCobranca";
        private readonly IConsultaAnuidadeCobrancaApplication _consultaAnuidadeCobrancaApp;
        private readonly IAnuidadeCobrancaApplication _anuidadeCobrancaApp;
        private readonly IUsuarioApplication _usuarioApp;
        private readonly IAreaApplication _areaApp;
        private readonly IPesquisaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication _pesquisaEmpresaProfissionalApp;
        private readonly IProcessoMotivoApplication _processoMotivoApp;
        private readonly IAnuidadeApplication _anuidadeApp;

        public AnuidadeCobrancaController(IConsultaAnuidadeCobrancaApplication consultaAnuidadeCobrancaApp, IAnuidadeCobrancaApplication anuidadeCobrancaApp, IUsuarioApplication usuarioApp,
            IAreaApplication areaApp, IPesquisaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication pesquisaEmpresaProfissionalApp, IProcessoMotivoApplication processoMotivoApp,
            IAnuidadeApplication anuidadeApp)
        {
            _consultaAnuidadeCobrancaApp = consultaAnuidadeCobrancaApp;
            _anuidadeCobrancaApp = anuidadeCobrancaApp;
            _usuarioApp = usuarioApp;
            _areaApp = areaApp;
            _pesquisaEmpresaProfissionalApp = pesquisaEmpresaProfissionalApp;
            _processoMotivoApp = processoMotivoApp;
            _anuidadeApp = anuidadeApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _anuidadeCobrancaApp.ObterPorIDVerificandoSePodeAcessarInformacao(id, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Anuidade/Cobranca/Visualizar/Visualizar.cshtml", PrepararVisualizacao(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        private VisualizarAnuidadeCobrancaViewModel PrepararVisualizacao(VisualizarAnuidadeCobrancaViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdmPostagem"));
            return viewModel;
        }
    }
}