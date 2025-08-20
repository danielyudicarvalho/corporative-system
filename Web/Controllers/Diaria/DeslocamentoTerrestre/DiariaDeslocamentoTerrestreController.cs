namespace MVC.Controllers.Diaria.DeslocamentoTerrestre
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Diaria.DeslocamentoTerrestre;
    using Application.ViewModel.Diaria.DeslocamentoTerrestre.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaDeslocamentoTerrestreController : BaseController
    {
        private const string controller = "DiariaDeslocamentoTerrestre";
        private readonly IConsultaDiariaDeslocamentoTerrestreApplication _consultaApp;
        private readonly IDiariaDeslocamentoTerrestreApplication _deslocamentoTerrestreApp;
        private readonly IMunicipioApplication _municipioApp;

        public DiariaDeslocamentoTerrestreController(IConsultaDiariaDeslocamentoTerrestreApplication consultaApp, IDiariaDeslocamentoTerrestreApplication deslocamentoTerrestreApp,
            IMunicipioApplication municipioApp)
        {
            _consultaApp = consultaApp;
            _deslocamentoTerrestreApp = deslocamentoTerrestreApp;
            _municipioApp = municipioApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _deslocamentoTerrestreApp.ObterParaVisualizar(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/DeslocamentoTerrestre/Visualizar/Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _deslocamentoTerrestreApp.Ativar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/DeslocamentoTerrestre/Visualizar/_Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _deslocamentoTerrestreApp.Cancelar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/DeslocamentoTerrestre/Visualizar/_Visualizar.cshtml", ConfigurarParaVisualizar(viewModel));
        }

        private VisualizarDiariaDeslocamentoTerrestreViewModel ConfigurarParaVisualizar(VisualizarDiariaDeslocamentoTerrestreViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}