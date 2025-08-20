namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("AguardandoAutorizacaoPassagem", Controller)]
        public ActionResult AguardandoAutorizacaoPassagem()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Cotacao/Autorizacao/Manutencao/Index.cshtml", ConsultaAguardandoAutorizacaoPassagem(new ConsultaCotacaoAguardandoAutorizacaoViewModel()));
        }

        [HttpPost, PermissaoAcesso("AguardandoAutorizacaoPassagem", Controller)]
        public ActionResult ConsultaCotacaoAguardandoAutorizacaoPassagemPaginacao(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Cotacao/Autorizacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAutorizacaoPassagem(viewModel));
        }

        private ConsultaCotacaoAguardandoAutorizacaoViewModel ConsultaAguardandoAutorizacaoPassagem(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaCotacaoAguardandoAutorizacaoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}