namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.GestaoDocumento.Passo.PalavraChave;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo3(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _geDocApp.ObterParaInformarPalavraChave(id);
            if (viewModel.EhValido) return View("~/Views/GestaoDocumento/Novo/Passo/PalavraChave/PalavraChave.cshtml", ConfigurarViewModelPasso3(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo3(Passo3PalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _geDocApp.InformarPalavraChave(viewModel.Codigo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/GestaoDocumento/Novo/Passo/PalavraChave/PalavraChave.cshtml", ConfigurarViewModelPasso3(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CadastrarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _palavraChaveApp.Inserir(viewModel.Descricao, UsuarioLogado);
            if (!_palavraChaveApp.Entidade.EhValido) return AlertErro(_palavraChaveApp.Entidade.ObterMensagens());

            EmiteMensagem(_palavraChaveApp.Entidade.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/PalavraChave/_DropPalavrasChaves.cshtml", ConfigurarViewModelPasso3(new Passo3PalavraChaveGeDocViewModel()));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso3 = _geDocApp.AdicionarPalavraChave(viewModel, UsuarioLogado);
            if (!viewModelPasso3.EhValido) return AlertErro(viewModelPasso3.ObterMensagens());

            EmiteMensagem(viewModelPasso3.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/PalavraChave/_Palavras.cshtml", viewModelPasso3);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult MarcarPalavraChaveParaSerCancelada(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso3 = _geDocApp.MarcarPalavraChaveParaSerCancelada(viewModel, UsuarioLogado);
            EmiteMensagem(viewModelPasso3.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/PalavraChave/_Palavras.cshtml", viewModelPasso3);
        }

        private Passo3PalavraChaveGeDocViewModel ConfigurarViewModelPasso3(Passo3PalavraChaveGeDocViewModel viewModel)
        {
            viewModel.PalavrasChaves = _palavraChaveApp.ObterPalavrasAtivasSelectList();
            return viewModel;
        }
    }
}