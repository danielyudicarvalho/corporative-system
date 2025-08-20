namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Manutencao.Solicitacao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("IndexBeneficiario", Controller)]
        public ActionResult IndexBeneficiario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Manutencao/Solicitacao/Beneficiario/Index.cshtml", new ConsultaDiariaSolicitacaoViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller) });
        }

        [HttpPost, PermissaoAcesso("IndexBeneficiario", Controller)]
        public ActionResult ConsultaDiariaSolicitacaoBeneficiarioPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Diaria/Manutencao/Solicitacao/Beneficiario/_ResultadoPaginacao.cshtml", ConsultaBeneficiario(viewModel));
        }

        private ConsultaDiariaSolicitacaoViewModel ConsultaBeneficiario(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacaoPorBeneficiario(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}