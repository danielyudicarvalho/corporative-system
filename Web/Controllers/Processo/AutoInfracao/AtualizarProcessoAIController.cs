namespace MVC.Controllers.Processo.AutoInfracao
{
    using Architecture;
    using MVC.Hubs.Processo;
    using System.Threading;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("AtualizarProcesso", _controller)]
        public ActionResult AtualizarProcesso()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Atualizar/AtualizarProcesso.cshtml");
        }

        [PermissaoAcesso("AtualizarProcesso", _controller)]
        public void ProcessarAtualizarProcesso()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarProcessoAutoInfracao = new AtualizarProcessoAutoInfracaoHub();
            atualizarProcessoAutoInfracao.IniciandoAtualizacaoProcesso();
            Thread.Sleep(500);

            _processoAutoInfracaoApp.AtualizarProcessos(atualizarProcessoAutoInfracao.AtualizacaoProcesso, atualizarProcessoAutoInfracao.FimAtualizacaoProcesso, UsuarioLogado);
        }
    }
}