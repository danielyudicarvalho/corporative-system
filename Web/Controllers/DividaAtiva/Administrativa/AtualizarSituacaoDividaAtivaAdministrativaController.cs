namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using MVC.Hubs.DividaAtiva;
    using System.Linq;
    using System.Threading;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("AtualizarSituacao", controller)]
        public ActionResult AtualizarSituacao(AtualizarSituacaoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmApp.AtualizarSituacaoManual(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Histórico));
        }

        [HttpGet, PermissaoAcesso("AtualizarSituacao", controller)]
        public JsonResult ObterMotivosPelaSituacao(ESituacaoDividaAtiva situacaoValorID)
        {
            return Json(_processoMotivoApp.ObterAtivosPorSituacaoDividaAtivaAdm(situacaoValorID).AsEnumerable().Select(x => new Select2 { id = x.ProcessoMotivoID, text = x.Descricao }), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AtualizarSituacaoDividaAtivaAdm", controller)]
        public ActionResult AtualizarSituacaoDividaAtivaAdm()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/DividaAtiva/Administrativa/AtualizarSituacao.cshtml");
        }

        [PermissaoAcesso("AtualizarSituacaoDividaAtivaAdm", controller)]
        public void ProcessarAtualizarSituacaoDividaAtivaAdm()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarSituacaoDividaAtivaAdmHub = new AtualizarSituacaoDividaAtivaAdmHub();
            atualizarSituacaoDividaAtivaAdmHub.IniciandoAtualizacao();
            Thread.Sleep(500);

            _dividaAtivaAdmApp.AtualizarSituacaoAutomatica(atualizarSituacaoDividaAtivaAdmHub.Atualizacao, atualizarSituacaoDividaAtivaAdmHub.FimAtualizacao, UsuarioLogado);
            _anuidadeCobrancaApp.AtualizarCobrancasComSituacaoEncaminharParaDividaQueHouvePagamento(atualizarSituacaoDividaAtivaAdmHub.AtualizacaoCobrancaAnuidade,atualizarSituacaoDividaAtivaAdmHub.FimAtualizacao,UsuarioLogado);
        }


        [PermissaoAcesso("RevisaoDecisaoAI", controller)]
        public ActionResult RevisaoDecisaoAI(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _gerarProcessoDividaAtivaAutoInfracaoApp.RevisaoDecisaoAI(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Histórico));
        }
    }
}