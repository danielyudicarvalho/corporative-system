namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao.Aprovacao;
    using Application.ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [HttpPost, PermissaoAcesso("AguardandoAprovacao", Controller)]
        public ActionResult Aprovar(ConsultaDiariaAprovacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.Aprovar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Aprovacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAprovacao(viewModel));
        }

        [PermissaoAcesso("AguardandoAprovacao", Controller)]
        public ActionResult CarregarModalRejeitarOuSolicitarCorrecao(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel ?? new RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel();
            if (viewModel.Rejeitar) viewModel.Motivos = _diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Rejeitar_solicitação_diária);
            return PartialView("~/Views/Diaria/Solicitacao/Aprovacao/Manutencao/_ModalRejeitarOuSolicitarCorrecao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AguardandoAprovacao", Controller)]
        public ActionResult Rejeitar(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.Rejeitar(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Aprovacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAprovacao(viewModel));
        }

        [HttpPost, PermissaoAcesso("AguardandoAprovacao", Controller)]
        public ActionResult SolicitarCorrecao(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _diariaSolicitacaoApp.SolicitarCorrecao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Aprovacao/Manutencao/_ResultadoPaginacao.cshtml", ConsultaAguardandoAprovacao(viewModel));
        }
    }
}