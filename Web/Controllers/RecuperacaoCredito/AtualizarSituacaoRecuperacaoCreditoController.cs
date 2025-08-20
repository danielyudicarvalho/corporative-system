namespace MVC.Controllers.RecuperacaoCredito
{
    using Architecture;
    using Hubs.RecuperacaoCredito;
    using System.Threading;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("AtualizarSituacao", controller)]
        public ActionResult AtualizarSituacao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/RecuperacaoCredito/AtualizarSituacao.cshtml");
        }

        [PermissaoAcesso("AtualizarSituacao", controller)]
        public void ProcessarAtualizarSituacao()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarSituacaoRecuperacaoCreditoHub = new AtualizarSituacaoRecuperacaoCreditoHub();
            atualizarSituacaoRecuperacaoCreditoHub.IniciandoAtualizacao();
            Thread.Sleep(500);

            _recuperacaoCreditoApp.AtualizarSituacao(atualizarSituacaoRecuperacaoCreditoHub.Atualizacao, atualizarSituacaoRecuperacaoCreditoHub.FimAtualizacao, UsuarioLogado);
        }
    }
}