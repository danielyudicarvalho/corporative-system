namespace MVC.Controllers.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.Manutencao.Solicitacao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaPrestacaoContaController
    {
        [PermissaoAcesso("AguardandoPrestarContas", controller)]
        public ActionResult AguardandoPrestarContas()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/PrestacaoConta/Beneficiario/Manutencao/Index.cshtml", ConsultaDiariaAguardandoPrestarContas(new ConsultaDiariaSolicitacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("AguardandoPrestarContas", controller)]
        public ActionResult ConsultaDiariaAguardandoPrestarContasPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/PrestacaoConta/Beneficiario/Manutencao/_ResultadoPaginacao.cshtml", ConsultaDiariaAguardandoPrestarContas(viewModel));
        }

        private ConsultaDiariaSolicitacaoViewModel ConsultaDiariaAguardandoPrestarContas(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaBeneficiarioAguardandoPrestarContasApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DiariaSolicitacao"));
            return viewModel;
        }
    }
}