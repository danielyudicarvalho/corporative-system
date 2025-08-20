namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/TermoConfissao/Manutencao/Interessado/Index.cshtml");
        }

        [HttpPost, PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressadoDividaPaginacao(ConsultaInteressadoDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/DividaAtiva/TermoConfissao/Manutencao/Interessado/_ResultadoPaginacao.cshtml", ConsultaInteressado(viewModel));
        }

        private ConsultaInteressadoDividaAtivaTermoConfissaoViewModel ConsultaInteressado(ConsultaInteressadoDividaAtivaTermoConfissaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaInteressadoDividaAtivaTermoConfissaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}