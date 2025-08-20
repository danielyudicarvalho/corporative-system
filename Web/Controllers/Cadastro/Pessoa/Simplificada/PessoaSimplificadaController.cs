namespace MVC.Controllers.Cadastro.Pessoa.Simplificada
{
    using Application.Interfaces.Modules.Cadastro.Pessoa.Simplificada;
    using Application.ViewModel.Cadastro.Componentes;
    using Architecture;
    using System.Web.Mvc;

    public partial class PessoaSimplificadaController : BaseController
    {
        private const string controller = "PessoaSimplificada";
        private readonly IConsultaPessoaSimplificadaApplication _consultaPessoaSimplificadaApp;
        private readonly IPessoaSimplificadaApplication _pessoaSimplificadaApp;

        public PessoaSimplificadaController(IConsultaPessoaSimplificadaApplication consultaPessoaSimplificadaApp, IPessoaSimplificadaApplication pessoaSimplificadaApp)
        {
            _consultaPessoaSimplificadaApp = consultaPessoaSimplificadaApp;
            _pessoaSimplificadaApp = pessoaSimplificadaApp;
        }

        [PermissaoAcesso("VincularUsuario", controller)]
        public ActionResult VincularUsuario(int id)
        {
            return !UsuarioEstaLogado ? RedirectToAction("UsuarioNaoEstaLogado") : RedirectToAction("VincularUsuario", "PessoaJuridica", new { id });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarPessoa(string cpfCnpj)
        {
            var viewModel = _pessoaSimplificadaApp.ValidarCadastro(cpfCnpj);

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/Cadastro/Componentes/PessoaSimplificada/_InformacoesPessoa.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(PessoaSimplificadaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _pessoaSimplificadaApp.Inserir(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Cadastro/Componentes/PessoaSimplificada/_InformacoesPessoa.cshtml", viewModel);
        }

        [PermissaoAcesso("ContasBancarias", controller)]
        public ActionResult ContasBancarias(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return RedirectToAction("ContasBancarias", "ContaBancaria", new { id });
        }
    }
}