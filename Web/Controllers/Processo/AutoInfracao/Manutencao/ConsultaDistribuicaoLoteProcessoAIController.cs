namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote;
    using Architecture;
    using System.Web.Mvc;

    public partial class DistribuicaoLoteProcessoAIController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Distribuir/Lote/Index.cshtml", new ConsultaDistribuicaoLoteProcessoAIViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaDistribuicaoLoteProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Processo/AutoInfracao/Distribuir/Lote/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _distribuirEmLoteProcessoAiApp.ObterPorID(id);

            if (viewModel == null) return RedirectToAction("Index");

            return View("~/Views/Processo/AutoInfracao/Distribuir/Lote/Visualizar/Visualizar.cshtml", viewModel);
        }
    }
}