namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("IndexAutuado", _controller)]
        public ActionResult IndexAutuado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Manutencao/EmpresaProfissional/Index.cshtml", new ConsultaProcessoAutoInfracaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller) });
        }

        [HttpPost, PermissaoAcesso("IndexAutuado", _controller)]
        public ActionResult ConsultaProcessoPaginacaoAutuado(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _consultaProcessoAIEmpresaProfissionalApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return PartialView("~/Views/Processo/AutoInfracao/Manutencao/EmpresaProfissional/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("VisualizarAutuado", _controller)]
        public ActionResult VisualizarAutuado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaVisualizarPorAutuado(id, UsuarioLogado);
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            if (viewModel.EhValido) return View("~/Views/Processo/AutoInfracao/Visualizar/Autuado/Visualizar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("IndexAutuado");
        }
    }
}