namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [HttpPost, PermissaoAcesso("AlterarModalidade", _controller)]
        public ActionResult AlterarModalidade(AlterarModalidadeProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.AlterarModalidade(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Histórico));
        }

        [PermissaoAcesso("AlterarModalidade", _controller)]
        public ActionResult CarregarFormModalAlterarModalidade(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_FormModalAlterarModalidade.cshtml", new AlterarModalidadeProcessoAIViewModel
            {
                ProcessoAutoInfracaoID = id,
                ModalidadeAtualValorID = _processoAutoInfracaoApp.ObterParaVisualizar(id)?.ModalidadeValorID,
                Motivos = _processoMotivoApp.ObterAtivosPorAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao.Alterar_Modalidade)
            });
        }
    }
}