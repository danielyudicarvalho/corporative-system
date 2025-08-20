namespace MVC.Controllers.RecuperacaoCredito
{
    using Application.ViewModel.RecuperacaoCredito.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/RecuperacaoCredito/Manutencao/Interessado/Index.cshtml", new ConsultaRecuperacaoCreditoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressadoRecuperacaoCreditoPaginacao(ConsultaRecuperacaoCreditoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ConsultaInteressado(ref viewModel);
            return PartialView("~/Views/RecuperacaoCredito/Manutencao/Interessado/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarInteressado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterParaVisualizarVerificandoSePodeAcessarInformacao(id, UsuarioLogado);
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/RecuperacaoCredito/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModel));
        }

        private void ConsultaInteressado(ref ConsultaRecuperacaoCreditoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaInteressadoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}