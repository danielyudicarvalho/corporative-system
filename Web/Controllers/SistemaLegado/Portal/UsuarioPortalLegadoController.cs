namespace MVC.Controllers.SistemaLegado.Portal
{
    using System.Web.Mvc;
    using Application.Interfaces.Modules.SistemaLegado.Portal;
    using Architecture;
    public class UsuarioPortalLegadoController : BaseController
    {
        private const string controller = "UsuarioPortalLegado";

        private readonly IUsuarioPortalLegadoApplication usuarioPortalLegadoApp;

        public UsuarioPortalLegadoController(IUsuarioPortalLegadoApplication usuarioPortalLegadoApp)
        {
            this.usuarioPortalLegadoApp = usuarioPortalLegadoApp;
        }

        [PermissaoAcesso("AlterarSenha", controller)]
        public ActionResult Index()
        {
            var viewModel = usuarioPortalLegadoApp.ObterPorCpfCnpj(UsuarioLogado.CPF);

            if (viewModel == null) return RedirectToAction("Index", "Home");
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return View("~/Views/SistemaLegado/Portal/Visualizar.cshtml",viewModel);
        }

        [PermissaoAcesso("AlterarSenha", controller)]
        public PartialViewResult AlterarSenha()
        {
            var viewModel = usuarioPortalLegadoApp.ResetSenhaPadrao(UsuarioLogado.CPF);

            if (viewModel == null) return null;

           EmiteMensagem(viewModel.ObterMensagens(),true);
           viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

           return PartialView("~/Views/SistemaLegado/Portal/_Usuario.cshtml", viewModel);
        }
    }
}