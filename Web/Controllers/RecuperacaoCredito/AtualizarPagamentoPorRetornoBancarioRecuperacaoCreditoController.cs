namespace MVC.Controllers.RecuperacaoCredito
{
    using Architecture;
    using Hubs.RecuperacaoCredito;
    using System.Threading;
    using System.Web.Mvc;

    public partial class RecuperacaoCreditoController
    {
        [PermissaoAcesso("AtualizarPagamentoPorRetornoBancario", controller)]
        public ActionResult AtualizarPagamentoPorRetornoBancario()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

            return View("~/Views/RecuperacaoCredito/AtualizarPagamento.cshtml");
        }

        [PermissaoAcesso("AtualizarPagamentoPorRetornoBancario", controller)]
        public void ProcessarPagamentoPorRetornoBancario()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarSituacaoRecuperacaoCreditoHub = new AtualizarSituacaoRecuperacaoCreditoHub();
            atualizarSituacaoRecuperacaoCreditoHub.IniciandoAtualizacao();
            Thread.Sleep(500);

            _recuperacaoCreditoApp.AtualizarPagamentoPorRetornoBancario(atualizarSituacaoRecuperacaoCreditoHub.Atualizacao, atualizarSituacaoRecuperacaoCreditoHub.FimAtualizacao, UsuarioLogado);
        }


        [PermissaoAcesso("AtualizarPagamentoPorRetornoBancario", controller)]
        public void InsereAnuidadeAposQuitacao()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarSituacaoRecuperacaoCreditoHub = new AtualizarSituacaoRecuperacaoCreditoHub();
            atualizarSituacaoRecuperacaoCreditoHub.IniciandoAtualizacao();
            Thread.Sleep(500);

            _recuperacaoCreditoApp.InserirAnuidadeProfissionalEmpresaAposQuitacao(atualizarSituacaoRecuperacaoCreditoHub.Atualizacao, atualizarSituacaoRecuperacaoCreditoHub.FimAtualizacao, UsuarioLogado);
        }

    }
}