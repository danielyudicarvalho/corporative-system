namespace MVC.Controllers.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.Manutencao.Solicitacao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaPrestacaoContaController
    {
        [PermissaoAcesso("AguardandoAnalise", controller)]
        public ActionResult AguardandoAnalise()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/PrestacaoConta/AguardandoAnalise/Manutencao/Index.cshtml", new ConsultaDiariaSolicitacaoViewModel());
        }

        [HttpPost, PermissaoAcesso("AguardandoAnalise", controller)]
        public ActionResult ConsultaDiariaPrestacaoContaAguardandoAnalisePaginacao(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/PrestacaoConta/AguardandoAnalise/Manutencao/_ResultadoPaginacao.cshtml", ConsultaDiariaPrestacaoContaAguardandoAnalise(viewModel));
        }

        private ConsultaDiariaSolicitacaoViewModel ConsultaDiariaPrestacaoContaAguardandoAnalise(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaAguardandoAnaliseApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DiariaSolicitacao"));
            return viewModel;
        }
    }
}