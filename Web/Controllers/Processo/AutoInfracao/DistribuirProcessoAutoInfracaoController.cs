namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Distribuir;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [HttpPost, PermissaoAcesso("DistribuirProcesso", _controller)]
        public ActionResult DistribuirProcesso(DistribuirProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAutoInfracaoApp.DistribuirProcesso(viewModel, UsuarioLogado);
            if (!_processoAutoInfracaoApp.Entidade.EhValido) return AlertErro(_processoAutoInfracaoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAutoInfracaoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Histórico));
        }

        [PermissaoAcesso("DistribuirProcesso", _controller)]
        public JsonResult ObterRelatoresPorArea(int areaID)
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisParaDistribuiProcessoAutoInfracaoPorAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }
    }
}