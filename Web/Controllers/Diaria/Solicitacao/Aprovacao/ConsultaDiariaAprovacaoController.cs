namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AguardandoAprovacao", Controller)]
        public ActionResult AguardandoAprovacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Solicitacao/Aprovacao/Manutencao/Index.cshtml", ConsultaAguardandoAprovacao(new ConsultaDiariaAprovacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("AguardandoAprovacao", Controller)]
        public ActionResult ConsultaDiariaAprovacaoPaginacao(ConsultaDiariaAprovacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Solicitacao/Aprovacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAprovacao(viewModel));
        }

        private ConsultaDiariaAprovacaoViewModel ConsultaAguardandoAprovacao(ConsultaDiariaAprovacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaAprovacaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}