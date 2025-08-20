namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [HttpPost, PermissaoAcesso("AtualizarSituacao", _controller)]
        public ActionResult AtualizarSituacaoProcessoAI(AtualizarSituacaoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.AtualizarSituacao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Histórico));
        }

        [PermissaoAcesso("AtualizarSituacao", _controller)]
        public JsonResult Select2QueryMotivosAtualizarSituacao(ESituacaoProcessoAutoInfracao situacaoProcessoAutoInfracao)
        {
            return Json(_processoMotivoApp.ObterAtivosPorSituacaoProcessoAutoInfracao(situacaoProcessoAutoInfracao).Select(x => new Select2 { text = x.Descricao, id = x.ProcessoMotivoID }), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AtualizarSituacao", _controller)]
        public JsonResult ObterProcessoMotivoNulidadeUltimoJulgamento(int id)
        {
            var processoMotivoViewModel = _processoAutoInfracaoApp.ObterProcessoMotivoNulidadeUltimoJulgamento(id);
            return Json(processoMotivoViewModel?.Descricao ?? string.Empty, JsonRequestBehavior.AllowGet);
        }
    }
}