namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [HttpPost, PermissaoAcesso("TransferirJulgamento", _controller)]
        public ActionResult CarregarModalParaTransferirJulgamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.CarregarModalParaTransferirJulgamento(id);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Julgamento/Transferir/_ModalTransferirJulgamento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("TransferirJulgamento", _controller)]
        public ActionResult TransferirJulgamento(TransferirJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAutoInfracaoViewModel = _processoAutoInfracaoApp.TransferirJulgamento(viewModel, UsuarioLogado);
            if (!processoAutoInfracaoViewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Julgamento));
        }
    }
}