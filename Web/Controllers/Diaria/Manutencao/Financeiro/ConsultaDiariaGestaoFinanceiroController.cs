namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Manutencao.Financeiro;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("ConsultaGestaoFinanceiro", Controller)]
        public ActionResult ConsultaGestaoFinanceiro()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Manutencao/Financeiro/Index.cshtml", new ConsultaDiariaGestaoFinanceiroViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller) });
        }

        [HttpPost, PermissaoAcesso("ConsultaGestaoFinanceiro", Controller)]
        public ActionResult ConsultaGestaoFinanceiroPaginacao(ConsultaDiariaGestaoFinanceiroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Manutencao/Financeiro/_ResultadoPaginacao.cshtml", ConsultaConsultaGestaoFinanceiro(viewModel));
        }

        private ConsultaDiariaGestaoFinanceiroViewModel ConsultaConsultaGestaoFinanceiro(ConsultaDiariaGestaoFinanceiroViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDiariaGestaoFinanceiroApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}