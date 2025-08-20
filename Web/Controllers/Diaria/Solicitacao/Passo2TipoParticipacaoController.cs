namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Passo;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo2(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaInformarTipoParticipacao(id);
            if (!viewModel.EhValido) return RedirecionarParaIndex();

            return View("~/Views/Diaria/Solicitacao/Passo/TipoParticipacao.cshtml", ConfigurarViewModelPasso2(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo2(Passo2TipoParticipacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.InformarTipoParticipacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo3", new { id = viewModel.DiariaSolicitacaoID });

            return View("~/Views/Diaria/Solicitacao/Passo/TipoParticipacao.cshtml", ConfigurarViewModelPasso2(viewModel));
        }

        private Passo2TipoParticipacaoViewModel ConfigurarViewModelPasso2(Passo2TipoParticipacaoViewModel viewModel)
        {
            viewModel.Agendas = _agendaReuniaoApp.ObterAgendasValidasPorTipoParticipacao(viewModel.TipoParticipacaoValorID);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}