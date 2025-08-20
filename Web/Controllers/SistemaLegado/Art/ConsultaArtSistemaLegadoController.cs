namespace MVC.Controllers.SistemaLegado.Art
{
    using Application.ViewModel.SistemaLegado.Art.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ArtSistemaLegadoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/SistemaLegado/Art/Manutencao/Index.cshtml", new ConsultaArtSistemaLegadoViewModel
            {
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaArtSistemaLegadoPaginacao(ConsultaArtSistemaLegadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/SistemaLegado/Art/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ConsultaArtSistemaLegadoViewModel Consulta(ConsultaArtSistemaLegadoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaArtSistemaLegadoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}