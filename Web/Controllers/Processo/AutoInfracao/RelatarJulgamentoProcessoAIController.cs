namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Julgamento;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("Relatar", _controller)]
        public ActionResult Relatar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaRelatar(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Julgamento });

            return View("~/Views/Processo/AutoInfracao/Julgamento/Relatar.cshtml", ConfigurarViewModelParaRelatar(viewModel));
        }

        [HttpPost, PermissaoAcesso("Relatar", _controller)]
        public ActionResult Relatar(RelatarJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.Relatar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAutoInfracaoID, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Julgamento });

            return View("~/Views/Processo/AutoInfracao/Julgamento/Relatar.cshtml", ConfigurarViewModelParaRelatar(viewModel));
        }

        [PermissaoAcesso("AlterarSituacaoRelato", _controller)]
        public ActionResult CarregarFormModalAlterarSituacaoRelato(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_FormModalAlterarSituacaoRelato.cshtml", new AlterarSituacaoRelatoJulgamentoProcessoAIViewModel
            {
                ProcessoAutoInfracaoID = id,
                SituacaoAtualValorID = _processoAutoInfracaoApp.ObterParaVisualizar(id)?.ProcessoAIJulgamentoValido?.SituacaoRelatoValorID
            });
        }

        [HttpPost, PermissaoAcesso("AlterarSituacaoRelato", _controller)]
        public ActionResult AlterarSituacaoRelato(AlterarSituacaoRelatoJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.AlterarSituacaoRelato(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Julgamento));
        }

        [Authorize]
        public JsonResult Select2MotivosPorSituacaoProcessoAIJulgamentoRelator(ESituacaoProcessoAIJulgamentoRelator situacao)
        {
            if (!UsuarioEstaLogado || situacao <= 0) return Json(Enumerable.Empty<Select2>(), JsonRequestBehavior.AllowGet);

            return Json(_processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento((ESituacaoPenalidadeComSituacaoRelato)situacao).Select(m => new Select2(m.ProcessoMotivoID, m.Descricao)), JsonRequestBehavior.AllowGet);
        }

        private RelatarJulgamentoProcessoAIViewModel ConfigurarViewModelParaRelatar(RelatarJulgamentoProcessoAIViewModel viewModel)
        {
            if (!viewModel.SituacaoPenalidadeValorID.HasValue || !new[] { ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO, ESituacaoPenalidadeComSituacaoRelato.NULIDADE }.Contains(viewModel.SituacaoPenalidadeValorID.Value)) return viewModel;

            viewModel.Motivos = _processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento(viewModel.SituacaoPenalidadeValorID.Value);
            return viewModel;
        }
    }
}