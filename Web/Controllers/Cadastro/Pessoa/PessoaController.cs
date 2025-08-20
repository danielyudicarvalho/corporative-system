namespace MVC.Controllers.Cadastro
{
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro;

    public class PessoaController : BaseController
    {
        private readonly IPessoaApplication _pessoaApp;

        public PessoaController(IPessoaApplication pessoaApp)
        {
            _pessoaApp = pessoaApp;
        }

        [AllowAnonymous]
        public ActionResult ConfirmarTrocaEmail(string chave)
        {
            var viewModel = _pessoaApp.ConfirmarTrocaEmail(chave, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Index", "Home");
        }
    }
}