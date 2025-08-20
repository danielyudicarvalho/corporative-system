namespace MVC.Controllers.Cadastro.Cartorio
{
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Cartorio;
    public partial class CartorioController
    {

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Cadastro/Cartorio/Manutencao/Index.cshtml", new ConsultaCartorioViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaCartorioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Cadastro/Cartorio/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }
        private void Consulta(ref ConsultaCartorioViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}