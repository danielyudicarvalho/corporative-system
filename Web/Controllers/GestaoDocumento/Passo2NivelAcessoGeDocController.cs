namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.GestaoDocumento.Passo.NivelAcesso;
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo2(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _geDocApp.ObterParaInformarNivelAcesso(id);
            if (viewModel.EhValido) return View("~/Views/GestaoDocumento/Novo/Passo/NivelAcesso/NivelAcesso.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo2(Passo2NivelAcessoGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _geDocApp.InformarNivelAcesso(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo3", new { id = viewModel.Codigo });

            return View("~/Views/GestaoDocumento/Novo/Passo/NivelAcesso/NivelAcesso.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarNivelAcesso(AdicionarNivelAcessoGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso2 = _geDocApp.AdicionarNivelAcesso(viewModel, UsuarioLogado);
            if (!viewModelPasso2.EhValido) return AlertErro(viewModelPasso2.ObterMensagens());

            EmiteMensagem(viewModelPasso2.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/NivelAcesso/_Niveis.cshtml", viewModelPasso2);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterPerfisPorGrupoAcesso(EGrupoPerfil grupoPerfilValorID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoDocumento/Novo/Passo/NivelAcesso/_PerfisGrupoAcesso.cshtml", new AdicionarNivelAcessoGeDocViewModel { Perfis = _grupoAcessoPerfilApp.ObterPerfisAtivosPorGrupoAcesso(grupoPerfilValorID) });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult MarcarNivelAcessoParaSerCancelado(AdicionarNivelAcessoGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso2 = _geDocApp.MarcarNivelAcessoParaSerCancelado(viewModel, UsuarioLogado);
            EmiteMensagem(viewModelPasso2.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/Novo/Passo/NivelAcesso/_Niveis.cshtml", viewModelPasso2);
        }
    }
}