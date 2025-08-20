namespace MVC.Controllers.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Solicitacao;
    using Application.ViewModel.Diaria.Solicitacao.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities;
    using MVC.Hubs.Diaria;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;

    public partial class DiariaSolicitacaoController
    {
        [HttpPost, PermissaoAcesso("AlterarSituacao", Controller)]
        public ActionResult AlterarSituacao(AlterarSituacaoDiariaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _diariaSolicitacaoApp.AlterarSituacao(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens());
            return PartialView("~/Views/Diaria/Solicitacao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(viewModelVisualizar, EAbaPainelVisualizacaoDiaria.Histórico));
        }

        [PermissaoAcesso("AlterarSituacao", Controller)]
        public JsonResult Select2QueryMotivosAlterarSituacao(EAlterarSituacaoDiaria situacaoValorID)
        {
            return Json(_diariaMotivoApp.ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo.Reanálise_prestação_de_contas).Select(x => new Select2 { text = x.Text, id = x.Value }), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AtualizarSituacao", Controller)]
        public ActionResult AtualizarSituacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Diaria/Solicitacao/AtualizarSituacao/Atualizar.cshtml");
        }

        [HttpPost, PermissaoAcesso("AtualizarSituacao", Controller)]
        public void AtualizarSituacaoDiarias()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarSituacaoDiaria = new AtualizarSituacaoDiariaHub();
            atualizarSituacaoDiaria.IniciandoAtualizacaoDiaria();
            Thread.Sleep(500);

            _diariaSolicitacaoApp.AtualizarSituacao(atualizarSituacaoDiaria.AtualizacaoDiaria, atualizarSituacaoDiaria.FimAtualizacaoDiaria, UsuarioLogado);
        }
    }
}