namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.NovoAlterar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("Alterar", controller)]
        public ActionResult Alterar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdministrativoApp.ObterParaAlterar(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }

            viewModel = PrepararAlterarOuNovo(viewModel);
            return View("~/Views/Processo/Administrativo/Alterar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Alterar", controller)]
        public ActionResult Alterar(NovoAlterarProcessoAdministrativoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.Alterar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdministrativoID });

            viewModel = PrepararAlterarOuNovo(viewModel);
            return View("~/Views/Processo/Administrativo/Alterar.cshtml", viewModel);
        }
    }
}