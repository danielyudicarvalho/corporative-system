namespace MVC.Controllers.Processo.Atendimento
{
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcessoController
    {
        [PermissaoAcesso("IndexAguardandoValidacao", controller)]
        public ActionResult IndexAguardandoValidacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Atendimento/Manutencao/AguardandoValidacao/Index.cshtml", new ConsultaProcessoAtendimentoViewModel
            {
                MetodoConsulta = "ConsultaProcessoAguardandoValidacaoPaginacao",
                Servicos = _consultaProcessoAtendimentoApp.ObterServicosUtilizados()
            });
        }

        [HttpPost, PermissaoAcesso("IndexAguardandoValidacao", controller)]
        public ActionResult ConsultaProcessoAguardandoValidacaoPaginacao(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Atendimento/Manutencao/AguardandoValidacao/_ResultadoPaginacao.cshtml", ConsultaProcessoAguardandoValidacao(viewModel));
        }

        private ConsultaProcessoAtendimentoViewModel ConsultaProcessoAguardandoValidacao(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            viewModel = consultaProcessoAtendimentoAguardandoValidacaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}