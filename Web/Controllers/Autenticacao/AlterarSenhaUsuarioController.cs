namespace MVC.Controllers.Autenticacao
{
    using Application.ViewModel.Autenticacao.Usuario;
    using System;
    using System.Web.Mvc;
    public partial class UsuarioController
    {
        [Authorize]
        public ActionResult AlterarSenha()
        {
            var usuarioId = TempData["UsuarioID"] != null ? (TempData["UsuarioID"] as int? ?? 0) : UsuarioLogado.UsuarioID;
            var url = TempData["UrlRetorno"] != null ? TempData["UrlRetorno"] as string : string.Empty;
            return View("~/Views/Autenticacao/Usuario/AlterarSenha.cshtml", new UsuarioSenhaViewModel { UsuarioID = usuarioId, UrlRetorno = url });
        }

        /// <summary>
        /// POST: Página para alterar a SenhaDoUsuario do usuário que está logado.
        /// </summary>
        /// <returns></returns>
        [HttpPost, Authorize, ValidateInput(false)]
        public ActionResult AlterarSenha(UsuarioSenhaViewModel viewModel)
        {
            viewModel = _usuarioApp.AlterarSenha(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Autenticacao/Usuario/AlterarSenha.cshtml", viewModel);

            return string.IsNullOrEmpty(UsuarioLogado.PerfilNome) ?
                RedirectToAction("EscolhaGrupoAcessoPerfil", "Autenticacao") :
                RedirectToAction("Visualizar", "Usuario");
        }

        [AllowAnonymous]
        public ActionResult AlterarSenhaExterno(Guid id)
        {
            return View("~/Views/Autenticacao/Usuario/AlterarSenhaExterno.cshtml", new UsuarioSenhaViewModel { Codigo = id });
        }

        /// <summary>
        /// POST: Página para alterar a SenhaDoUsuario do usuário que não está logado.
        /// </summary>
        /// <returns></returns>
        [HttpPost,AllowAnonymous, ValidateInput(false)]
        public ActionResult AlterarSenhaExterno(UsuarioSenhaViewModel viewModel)
        {
            viewModel = _usuarioApp.AlterarSenhaExterno(viewModel);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Autenticacao/Usuario/AlterarSenhaExterno.cshtml", viewModel);

            return   RedirectToAction("Login", "Autenticacao");
        }
    }
}