namespace MVC.Controllers.Cadastro.Judicial
{
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Judicial;
    public partial class OrgaoJulgadorController
    {

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Judicial/OrgaoJulgador/Manutencao/Index.cshtml", new ConsultaOrgaoJulgadorViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaOrgaoJulgadorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Judicial/OrgaoJulgador/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }
        private void Consulta(ref ConsultaOrgaoJulgadorViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}