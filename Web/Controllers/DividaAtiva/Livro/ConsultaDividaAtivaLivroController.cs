namespace MVC.Controllers.DividaAtiva.Livro
{
    using System.Web.Mvc;
    using Application.ViewModel.DividaAtiva.Livro.Manutencao;
    using Architecture;

    public partial class DividaAtivaLivroController
    {
        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Livro/Manutencao/Index.cshtml", new ConsultaLivroDividaAtivaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaLivroDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/DividaAtiva/Livro/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaLivroDividaAtivaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
        }
    }
}