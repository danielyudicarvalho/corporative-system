namespace MVC.Controllers.Processo.Atendimento
{
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoController
    {
        [PermissaoAcesso("IndexAguardandoAprovacaoAdReferendum", controller)]
        public ActionResult IndexAguardandoAprovacaoAdReferendum()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Atendimento/Manutencao/AguardandoAprovacaoAdReferendum/Index.cshtml", new ConsultaProcessoAtendimentoViewModel
            {
                MetodoConsulta = "ConsultaProcessoAguardandoAprovacaoAdReferendumPaginacao",
                Servicos = _consultaProcessoAtendimentoApp.ObterServicosUtilizados()
            });
        }

        [HttpPost, PermissaoAcesso("IndexAguardandoAprovacaoAdReferendum", controller)]
        public ActionResult ConsultaProcessoAguardandoAprovacaoAdReferendumPaginacao(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Atendimento/Manutencao/AguardandoAprovacaoAdReferendum/_ResultadoPaginacao.cshtml", ConsultaProcessoAguardandoAprovacaoAdReferendum(viewModel));
        }

        private ConsultaProcessoAtendimentoViewModel ConsultaProcessoAguardandoAprovacaoAdReferendum(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            viewModel = _consultaProcessoAtendimentoAguardandoAprovacaoAdRefApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}