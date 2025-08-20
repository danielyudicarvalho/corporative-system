namespace MVC.Controllers.Processo.Administrativo
{
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Processo.Administrativo.NovoAlterar;

    public partial class ProcessoAdministrativoController
    {
        [HttpPost, PermissaoAcesso("ExcluirMonitor", controller)]
        public ActionResult ExcluirMonitor(NovoProcessoAdmMonitorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoViewModel = _processoAdministrativoApp.ExcluirMonitor(viewModel, UsuarioLogado);

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            processoViewModel.UsuarioLogado = UsuarioLogado;
            processoViewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaMonitores.cshtml", processoViewModel);
        }

        [HttpPost, PermissaoAcesso("InserirMonitor", controller)]
        public ActionResult InserirMonitor(NovoProcessoAdmMonitorViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoViewModel = _processoAdministrativoApp.InserirMonitor(viewModel, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido) return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            processoViewModel.UsuarioLogado = UsuarioLogado;
            processoViewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaMonitores.cshtml", processoViewModel);
        }
    }
}