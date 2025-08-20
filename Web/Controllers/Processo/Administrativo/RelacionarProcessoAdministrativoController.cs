namespace MVC.Controllers.Processo.Administrativo
{
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Processo.Administrativo;
    public partial class ProcessoAdministrativoController
    {
        [HttpPost, PermissaoAcesso("RelacionarProcesso", controller)]
        public ActionResult RelacionarProcesso(AnexarRelacionarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.RelacionarProcesso(viewModel, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido)
                return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens(), true);

            var visualizarViewModel = PrepararVisualizacao(viewModel.ProcessoAdministrativoID);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaRelacionados.cshtml", visualizarViewModel);
        }

        [PermissaoAcesso("ExcluirRelacionamento", controller)]
        public ActionResult ExcluirRelacionamento(int id, int processoAdmRelacionadoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.ExcluirRelacionamento(id, processoAdmRelacionadoID, UsuarioLogado);
            if (!_processoAdministrativoApp.Entidade.EhValido)
                return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens(), true);

            var visualizarViewModel = PrepararVisualizacao(id);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaRelacionados.cshtml", visualizarViewModel);
        }
    }
}