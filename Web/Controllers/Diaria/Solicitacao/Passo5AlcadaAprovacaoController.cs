namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Passo;
    using Architecture;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo5(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.ObterParaInformarAlcadaDeAprovacao(id);
            if (!viewModel.EhValido) return RedirecionarParaIndex();

            return View("~/Views/Diaria/Solicitacao/Passo/AlcadaAprovacao.cshtml", ConfigurarViewModelPasso5(viewModel));
        }

        [HttpPost, PermissaoAcesso("Inserir", Controller)]
        public ActionResult Passo5(Passo5AlcadaAprovacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.InformarAlcadaDeAprovacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Passo6", new { id = viewModel.DiariaSolicitacaoID });

            return View("~/Views/Diaria/Solicitacao/Passo/AlcadaAprovacao.cshtml", ConfigurarViewModelPasso5(viewModel));
        }

        private Passo5AlcadaAprovacaoViewModel ConfigurarViewModelPasso5(Passo5AlcadaAprovacaoViewModel viewModel)
        {
            viewModel.Alcadas = _alcadaAprovacaoApp.ObterAtivasPorTipoParcipacaoEPessoaID(viewModel.TipoParticipacaoValorID, UsuarioLogado.PessoaID);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}