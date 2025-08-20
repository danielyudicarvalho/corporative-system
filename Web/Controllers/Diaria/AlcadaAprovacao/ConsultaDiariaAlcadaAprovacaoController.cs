namespace MVC.Controllers.Diaria.AlcadaAprovacao
{
    using Application.ViewModel.Diaria.AlcadaAprovacao.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaAlcadaAprovacaoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDiariaAlcadaAprovacaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = _areaApp.ObterAreasQuePossuamAlcadasDeAprovacoesSelectList()
            };
            return View("~/Views/Diaria/AlcadaAprovacao/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaDiariaAlcadaAprovacaoPaginacao(ConsultaDiariaAlcadaAprovacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Diaria/AlcadaAprovacao/Manutencao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaDiariaAlcadaAprovacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}