namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaExecutivaController
    {
        [PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Executiva/Manutencao/Interessado/Index.cshtml");
        }

        [HttpPost, PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressadoDividaPaginacao(ConsultaInteressadoDividaAtivaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/DividaAtiva/Executiva/Manutencao/Interessado/_ResultadoPaginacao.cshtml", ConsultaInteressado(viewModel));
        }

        private ConsultaInteressadoDividaAtivaExecutivaViewModel ConsultaInteressado(ConsultaInteressadoDividaAtivaExecutivaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaInteressadoDividaAtivaExecutivaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}