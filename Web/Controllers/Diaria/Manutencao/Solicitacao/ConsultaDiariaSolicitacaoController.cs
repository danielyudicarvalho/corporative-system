namespace MVC.Controllers.Diaria.Solicitacao
{
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.Diaria.Manutencao.Solicitacao;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Index", Controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDiariaSolicitacaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller),
                Reunioes = _agendaReuniaoApp.ObterUtilizadasEmSolicitacoesSelectListItem()
            };
            return View("~/Views/Diaria/Manutencao/Solicitacao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", Controller)]
        public ActionResult ConsultaDiariaSolicitacaoPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Diaria/Manutencao/Solicitacao/_ResultadoPaginacao.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
        }
    }
}