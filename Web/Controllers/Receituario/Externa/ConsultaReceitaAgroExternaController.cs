namespace MVC.Controllers.Receituario.Externa
{
    using Application.ViewModel.Receituario.Externa.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ReceitaAgroExternaController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Receituario/Externa/Manutencao/Index.cshtml", new ConsultaReceitaAgroExternaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                UsuarioLogado = UsuarioLogado
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaReceitaAgroExternaPaginacao(ConsultaReceitaAgroExternaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Receituario/Externa/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaReceitaAgroExternaViewModel viewModel)
        {
            viewModel = _consultaReceitaAgroExternaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
        }
    }
}