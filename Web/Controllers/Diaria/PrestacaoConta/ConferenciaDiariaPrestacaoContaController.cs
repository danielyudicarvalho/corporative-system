namespace MVC.Controllers.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.PrestacaoConta.Conferencia;
    using Architecture;
    using System.Web.Mvc;
    public partial class DiariaPrestacaoContaController
    {
        [PermissaoAcesso("AguardandoConfirmacao", controller)]
        public ActionResult AguardandoConfirmacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/PrestacaoConta/Conferir/Index.cshtml", new ConferirPrestacaoContaDiariaViewModel());
        }

        [HttpPost, PermissaoAcesso("AguardandoConfirmacao", controller)]
        public ActionResult ConsultaDiariaPrestacaoContaAguardandoConfirmacaoPaginacao(ConferirPrestacaoContaDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ConsultaDiariaPrestacaoContaAguardandoConfirmacao(viewModel);

            return PartialView("~/Views/Diaria/PrestacaoConta/Conferir/_ResultadoPaginacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AguardandoConfirmacao", controller)]
        public ActionResult Confirmar(ConferirPrestacaoContaDiariaViewModel viewModel)
        {
            viewModel = _prestacaoContaApp.Confirmar(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel.DiariasPrestacoesConta.Clear();

            ConsultaDiariaPrestacaoContaAguardandoConfirmacao(viewModel);

            return PartialView("~/Views/Diaria/PrestacaoConta/Conferir/_ResultadoPaginacao.cshtml", viewModel);
        }


        [HttpPost, PermissaoAcesso("AguardandoConfirmacao", controller)]
        public ActionResult ConfirmarRefazer(ConfirmarRefazerPrestacaoContaDiariaViewModel viewModel)
        {
            viewModel = _prestacaoContaApp.ConfirmarRefazer(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());


            var consultaViewModel = new ConferirPrestacaoContaDiariaViewModel();

            ConsultaDiariaPrestacaoContaAguardandoConfirmacao(consultaViewModel);

            return PartialView("~/Views/Diaria/PrestacaoConta/Conferir/_ResultadoPaginacao.cshtml", consultaViewModel);
        }

        private void ConsultaDiariaPrestacaoContaAguardandoConfirmacao(ConferirPrestacaoContaDiariaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaConferenciaDiariaPrestacaoContaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("DiariaSolicitacao"));
        }
    }
}