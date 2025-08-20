namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Cotacao;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("VisualizarCotacao", Controller)]
        public ActionResult VisualizarCotacao(Guid id, string urlRetorno, int? diariaCotacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _cotacaoPassagemApp.ObterParaVisualizarCotacao(id, diariaCotacaoID);
            if (!viewModel.EhValido) EmiteMensagem(viewModel.ObterMensagens());
            viewModel.UrlRetorno = urlRetorno;
            return View("~/Views/Diaria/Cotacao/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizacaoCotacao(viewModel));
        }

        private VisualizarDiariaCotacaoViewModel ConfigurarViewModelVisualizacaoCotacao(VisualizarDiariaCotacaoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}