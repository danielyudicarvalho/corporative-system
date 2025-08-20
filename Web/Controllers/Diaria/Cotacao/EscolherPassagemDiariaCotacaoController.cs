namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Cotacao;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("EscolherPassagem", Controller)]
        public ActionResult EscolherPassagem(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _cotacaoPassagemApp.ObterParaEscolherPassagem(id);
            if (viewModel.EhValido) return View("~/Views/Diaria/Cotacao/EscolherPassagem.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("VisualizarCotacao", new { id });
        }

        [HttpPost, PermissaoAcesso("EscolherPassagem", Controller)]
        public ActionResult EscolherPassagem(EscolherPassagemViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cotacaoPassagemApp.EscolherPassagem(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("VisualizarCotacao", new { id = viewModel.Codigo });

            return View("~/Views/Diaria/Cotacao/EscolherPassagem.cshtml", viewModel);
        }
    }
}