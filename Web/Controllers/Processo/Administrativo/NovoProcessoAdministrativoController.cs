namespace MVC.Controllers.Processo.Administrativo
{
    using System.Web.Mvc;
    using Application.ViewModel.Processo.Administrativo.NovoAlterar;
    using Architecture;
    using Application.Interfaces.Modules.Processo.Administrativo;

    public partial class ProcessoAdministrativoController
    {
        private readonly IProcessoAdmInteressadoApplication _processoAdmInteressadoApp;

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = PrepararAlterarOuNovo(null);

            return View("~/Views/Processo/Administrativo/Novo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        [ValidateInput(false)]
        public ActionResult Inserir(NovoAlterarProcessoAdministrativoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.Novo(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdministrativoID });

            viewModel = PrepararAlterarOuNovo(viewModel);
            return View("~/Views/Processo/Administrativo/Novo.cshtml", viewModel);
        }
    }
}