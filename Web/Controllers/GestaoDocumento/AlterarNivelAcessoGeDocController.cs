namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.GestaoDocumento.Passo.NivelAcesso;
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("AlterarNivelAcesso", controller)]
        public ActionResult AlterarNivelAcesso(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _geDocApp.ObterParaAlterarNivelAcesso(id);
            if (viewModel.EhValido) return View("~/Views/GestaoDocumento/AlterarNivelAcesso/Alterar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("AlterarNivelAcesso", controller)]
        public ActionResult AlterarNivelAcesso(Passo2NivelAcessoGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _geDocApp.AlterarNivelAcesso(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.Codigo });

            return View("~/Views/GestaoDocumento/AlterarNivelAcesso/Alterar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AlterarNivelAcesso", controller)]
        public ActionResult AdicionarNivelAcessoAlterarNivelAcesso(AdicionarNivelAcessoGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso2 = _geDocApp.AdicionarNivelAcesso(viewModel, UsuarioLogado);
            if (!viewModelPasso2.EhValido) return AlertErro(viewModelPasso2.ObterMensagens());

            EmiteMensagem(viewModelPasso2.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/AlterarNivelAcesso/_Niveis.cshtml", viewModelPasso2);
        }

        [PermissaoAcesso("AlterarNivelAcesso", controller)]
        public ActionResult ObterPerfisPorGrupoAcessoAlterarNivelAcesso(EGrupoPerfil grupoPerfilValorID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoDocumento/Novo/Passo/NivelAcesso/_PerfisGrupoAcesso.cshtml", new AdicionarNivelAcessoGeDocViewModel { Perfis = _grupoAcessoPerfilApp.ObterPerfisAtivosPorGrupoAcesso(grupoPerfilValorID) });
        }

        [PermissaoAcesso("AlterarNivelAcesso", controller)]
        public ActionResult MarcarNivelAcessoParaSerCanceladoAlterarNivelAcesso(AdicionarNivelAcessoGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelPasso2 = _geDocApp.MarcarNivelAcessoParaSerCancelado(viewModel, UsuarioLogado);
            EmiteMensagem(viewModelPasso2.ObterMensagens());
            return PartialView("~/Views/GestaoDocumento/AlterarNivelAcesso/_Niveis.cshtml", viewModelPasso2);
        }
    }
}