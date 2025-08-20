namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Julgamento;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("GerarOficio", _controller)]
        public ActionResult CarregarModalGerarOficioJulgamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.CarregarTextoPadraoGerarOficioJulgamento(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Julgamento/_ModalGerarOficio.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarOficio", _controller)]
        public ActionResult CarregarControleAssinaturaGerarEmitindoOficioJulgamento()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GerarOficioJulgamentoProcessoAIViewModel { Usuarios = _usuarioApp.ObterUsuariosLotadosEmAreasAtivas() };
            return PartialView("~/Views/Processo/AutoInfracao/Julgamento/_ControleAssinatura.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("GerarOficio", _controller)]
        public ActionResult SalvarOficio(GerarOficioJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.SalvarOficio(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Julgamento));
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("GerarOficio", _controller)]
        public ActionResult SalvarEmitindoOficio(GerarOficioJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.SalvarEmitindoOficio(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Julgamento));
        }
    }
}