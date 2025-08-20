namespace MVC.Controllers.Diaria.DeslocamentoTerrestre
{
    using Application.ViewModel.Diaria.DeslocamentoTerrestre.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaDeslocamentoTerrestreController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDiariaDeslocamentoTerrestreViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                MunicipiosOrigem = _municipioApp.ObterMunicipiosOrigemDeslocamentoTerrestre(),
                MunicipiosDestino = _municipioApp.ObterMunicipiosDestinoDeslocamentoTerrestre()
            };
            return View("~/Views/Diaria/DeslocamentoTerrestre/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaDiariaDeslocamentoTerrestrePaginacao(ConsultaDiariaDeslocamentoTerrestreViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Diaria/DeslocamentoTerrestre/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaDiariaDeslocamentoTerrestreViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}