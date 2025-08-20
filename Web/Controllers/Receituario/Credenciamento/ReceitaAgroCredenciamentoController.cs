namespace MVC.Controllers.Receituario.Credenciamento
{
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Receiturario.Credenciamento;
    using Architecture;
    using System.Web.Mvc;

    public partial class ReceitaAgroCredenciamentoController : BaseController
    {
        private const string controller = "ReceitaAgroCredenciamento";
        private readonly IReceitaAgroCredenciamentoApplication _receitaAgroCredenciamentoApp;
        private readonly IConsultaReceitaAgroCredenciamentoApplication _consultaReceitaAgroCredenciamentoApp;
        private readonly IPessoaApplication pessoaApp;

        public ReceitaAgroCredenciamentoController(IReceitaAgroCredenciamentoApplication receitaAgroCredenciamentoApp, IConsultaReceitaAgroCredenciamentoApplication consultaReceitaAgroCredenciamentoApp, IPessoaApplication pessoaApp)
        {
            _receitaAgroCredenciamentoApp = receitaAgroCredenciamentoApp;
            _consultaReceitaAgroCredenciamentoApp = consultaReceitaAgroCredenciamentoApp;
            this.pessoaApp = pessoaApp;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _receitaAgroCredenciamentoApp.ObterParaVisualizar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Receituario/Credenciamento/Visualizar/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("VisualizarEmpresa", controller)]
        public ActionResult VisualizarEmpresa()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!UsuarioLogado.EhEmpresaSistema) return RedirectToAction("Index", "Home");

            var viewModel = _receitaAgroCredenciamentoApp.ObterParaVisualizarEmpresa(UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index", "Home");

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Receituario/Credenciamento/Visualizar/Visualizar.cshtml", viewModel);
        }

    }
}