namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Manutencao.Cotacao;
    using Architecture;
    using System.Web.Mvc;
    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("GestaoCotacaoPassagens", Controller)]
        public ActionResult GestaoCotacaoPassagens()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDiariaGestaoCotacaoPassagensViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller)
               
            };
            return View("~/Views/Diaria/Manutencao/Cotacao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GestaoCotacaoPassagens", Controller)]
        public ActionResult ConsultaGestaoCotacaoPassagensPaginacao(ConsultaDiariaGestaoCotacaoPassagensViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ConsultaGestaoCotacaoPassagens(ref viewModel);
            return PartialView("~/Views/Diaria/Manutencao/Cotacao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void ConsultaGestaoCotacaoPassagens(ref ConsultaDiariaGestaoCotacaoPassagensViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDiariaGestaoCotacaoPassagensApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
        }
    }
}