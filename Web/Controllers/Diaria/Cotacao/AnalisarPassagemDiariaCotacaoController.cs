namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Cotacao.Analisar;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AnalisarPassagem", Controller)]
        public ActionResult AnalisarPassagem(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _cotacaoPassagemApp.ObterParaAnalisarPassagem(id);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return View("~/Views/Diaria/Cotacao/AnalisarPassagem.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("VisualizarCotacao", new { id });
        }

        [HttpPost, PermissaoAcesso("AnalisarPassagem", Controller)]
        public ActionResult AnalisarPassagem(AnalisarPassagemViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cotacaoPassagemApp.AnalisarPassagem(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("VisualizarCotacao", new { id = viewModel.Codigo });

            return View("~/Views/Diaria/Cotacao/AnalisarPassagem.cshtml", viewModel);
        }
    }
}