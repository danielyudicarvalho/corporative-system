namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/TermoConfissao/Manutencao/Index.cshtml", new ConsultaDividaAtivaTermoConfissaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaTermoConfissaoPaginacao(ConsultaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/DividaAtiva/TermoConfissao/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaDividaAtivaTermoConfissaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}