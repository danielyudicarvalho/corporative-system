namespace MVC.Controllers.Processo.Atendimento
{
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoController
    {
        [PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaInteressado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Atendimento/Manutencao/Interessado/Index.cshtml", new ConsultaProcessoAtendimentoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                UsuarioLogado = UsuarioLogado,
                Servicos = _consultaProcessoAtendimentoInteressadoApp.ObterServicosUtilizados(UsuarioLogado)
            });
        }

        [HttpPost, PermissaoAcesso("ConsultaInteressado", controller)]
        public ActionResult ConsultaProcessoInteressadoPaginacao(ConsultaProcessoAtendimentoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Atendimento/Manutencao/Interessado/_ResultadoPaginacao.cshtml", ConsultaInteressado(vm));
        }

        private ConsultaProcessoAtendimentoViewModel ConsultaInteressado(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            viewModel = _consultaProcessoAtendimentoInteressadoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}