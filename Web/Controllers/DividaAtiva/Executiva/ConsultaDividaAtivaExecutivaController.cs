namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva.Manutencao;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaExecutivaController
    {
       [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Executiva/Manutencao/Index.cshtml", new ConsultaCobrancaDividaAtivaExecutivaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaCobrancaJudicialPaginacao(ConsultaCobrancaDividaAtivaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/DividaAtiva/Executiva/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaCobrancaDividaAtivaExecutivaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}