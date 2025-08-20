namespace MVC.Controllers.GestaoPessoal.Colaborador
{
    using Application.ViewModel.GestaoPessoal.Colaborador.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ColaboradorController
    {
        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/GestaoPessoal/Colaborador/Manutencao/Index.cshtml", new ConsultaColaboradorViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller),
                Lotacoes = _areaApp.ObterLotacoesColaboradores(),
                Enquadramentos = _cargoApp.ObterEnquadramentosColaboradores()
            });
        }

        [HttpPost, PermissaoAcesso("Index", _controller)]
        public ActionResult ConsultaColaboradorPaginacao(ConsultaColaboradorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoPessoal/Colaborador/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ConsultaColaboradorViewModel Consulta(ConsultaColaboradorViewModel viewModel)
        {
            viewModel = _consultaColaboradorApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}