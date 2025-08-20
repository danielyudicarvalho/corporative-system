namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [HttpPost, PermissaoAcesso("AtualizarAndamento", controller)]
        public ActionResult AtualizarAndamento(AndamentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.AtualizarAndamento(viewModel, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido) return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }
    }
}