namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("Instruir", _controller)]
        public ActionResult Instruir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaInstruir(id, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/Processo/AutoInfracao/InstrucaoTecnica/Instruir.cshtml", ConfigurarViewModelParaInstruir(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("Instruir", _controller)]
        public ActionResult Instruir(InstruirProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel.EnviandoParaRelato ? _processoAutoInfracaoApp.InstruirEnviandoParaRelato(viewModel, UsuarioLogado) : _processoAutoInfracaoApp.InstruirRelato(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAutoInfracaoID });

            return View("~/Views/Processo/AutoInfracao/InstrucaoTecnica/Instruir.cshtml", ConfigurarViewModelParaInstruir(viewModel));
        }

        private InstruirProcessoAIViewModel ConfigurarViewModelParaInstruir(InstruirProcessoAIViewModel viewModel)
        {
            if (!viewModel.SituacaoPenalidadeValorID.HasValue || !new[] { ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO, ESituacaoPenalidadeComSituacaoRelato.NULIDADE }.Contains(viewModel.SituacaoPenalidadeValorID.Value)) return viewModel;

            viewModel.Motivos = _processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento(viewModel.SituacaoPenalidadeValorID.Value);
            return viewModel;
        }
    }
}