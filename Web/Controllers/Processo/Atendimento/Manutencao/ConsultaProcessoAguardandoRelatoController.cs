namespace MVC.Controllers.Processo.Atendimento
{
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoController
    {
        [PermissaoAcesso("IndexAguardandoRelato", controller)]
        public ActionResult IndexAguardandoRelato()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Atendimento/Manutencao/AguardandoRelato/Index.cshtml", new ConsultaProcessoAtendimentoViewModel
            {
                MetodoConsulta = "ConsultaProcessoAguardandoRelatoPaginacao",
                Servicos = _consultaProcessoAtendimentoApp.ObterServicosUtilizados()
            });
        }

        [HttpPost, PermissaoAcesso("IndexAguardandoRelato", controller)]
        public ActionResult ConsultaProcessoAguardandoRelatoPaginacao(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Atendimento/Manutencao/AguardandoRelato/_ResultadoPaginacao.cshtml", ConsultaProcessoAguardandoRelato(viewModel));
        }

        private ConsultaProcessoAtendimentoViewModel ConsultaProcessoAguardandoRelato(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            viewModel = _consultaProcessoAtendimentoAguardandoRelatoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}