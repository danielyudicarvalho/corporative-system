namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.GestaoDocumento.Passo.PalavraChave;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("AlterarPalavraChave", controller)]
        public ActionResult AlterarPalavraChave(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _geDocApp.ObterParaAlterarPalavraChave(id);
            if (viewModel.EhValido) return View("~/Views/GestaoDocumento/AlterarPalavraChave/Alterar.cshtml", ConfigurarViewModelPasso3(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("AlterarPalavraChave", controller)]
        public ActionResult AlterarPalavraChave(Passo3PalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _geDocApp.AlterarPalavraChave(viewModel.Codigo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.Codigo });

            return View("~/Views/GestaoDocumento/AlterarPalavraChave/Alterar.cshtml", ConfigurarViewModelPasso3(viewModel));
        }

        [HttpPost, PermissaoAcesso("AlterarPalavraChave", controller)]
        public ActionResult CadastrarPalavraChaveAlterarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _palavraChaveApp.Inserir(viewModel.Descricao, UsuarioLogado);
            if (!_palavraChaveApp.Entidade.EhValido) return AlertErro(_palavraChaveApp.Entidade.ObterMensagens());

            EmiteMensagem(_palavraChaveApp.Entidade.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/PalavraChave/_DropPalavrasChaves.cshtml", ConfigurarViewModelPasso3(new Passo3PalavraChaveGeDocViewModel()));
        }

        [HttpPost, PermissaoAcesso("AlterarPalavraChave", controller)]
        public ActionResult AdicionarPalavraChaveAlterarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso3 = _geDocApp.AdicionarPalavraChave(viewModel, UsuarioLogado);
            if (!viewModelPasso3.EhValido) return AlertErro(viewModelPasso3.ObterMensagens());

            EmiteMensagem(viewModelPasso3.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/AlterarPalavraChave/_Palavras.cshtml", viewModelPasso3);
        }

        [PermissaoAcesso("AlterarPalavraChave", controller)]
        public ActionResult MarcarPalavraChaveParaSerCanceladaAlterarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso3 = _geDocApp.MarcarPalavraChaveParaSerCancelada(viewModel, UsuarioLogado);
            EmiteMensagem(viewModelPasso3.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/AlterarPalavraChave/_Palavras.cshtml", viewModelPasso3);
        }
    }
}