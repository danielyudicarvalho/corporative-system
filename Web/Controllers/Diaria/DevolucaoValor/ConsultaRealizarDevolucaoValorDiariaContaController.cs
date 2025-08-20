using Application.ViewModel.Diaria.Manutencao.Solicitacao;

namespace MVC.Controllers.Diaria.Solicitacao
{
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AguardandoRealizarDevolucaoValor", Controller)]
        public ActionResult AguardandoRealizarDevolucaoValor()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/DevolucaoValor/AguardandoRealizar/Index.cshtml", ConsultaDiariaAguardandoRealizarDevolucaoValor(new ConsultaDiariaSolicitacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("AguardandoRealizarDevolucaoValor", Controller)]
        public ActionResult ConsultaDiariaAguardandoRealizarDevolucaoValorPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/DevolucaoValor/AguardandoRealizar/_ResultadoPaginacao.cshtml", ConsultaDiariaAguardandoRealizarDevolucaoValor(viewModel));
        }

        private ConsultaDiariaSolicitacaoViewModel ConsultaDiariaAguardandoRealizarDevolucaoValor(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}