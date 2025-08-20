namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Administrativa/Manutencao/Interessado/Index.cshtml", new ConsultaInteressadoDividaAtivaAdministrativaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressadoDividaPaginacao(ConsultaInteressadoDividaAtivaAdministrativaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ConsultaInteressado(ref viewModel);
            return PartialView("~/Views/DividaAtiva/Administrativa/Manutencao/Interessado/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void ConsultaInteressado(ref ConsultaInteressadoDividaAtivaAdministrativaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaInteressadoDividaAtivaAdministrativaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}