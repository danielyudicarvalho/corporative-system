namespace MVC.Controllers.Anuidade.Cobranca
{
    using Architecture;
    using MVC.Hubs.Anuidade;
    using System.Threading;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [PermissaoAcesso("AtualizarAndamento", controller)]
        public ActionResult AtualizarAndamento()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Anuidade/Cobranca/AtualizarAndamento/AtualizarAndamento.cshtml");
        }

        [HttpPost, PermissaoAcesso("AtualizarAndamento", controller)]
        public void ProcessarAtualizarAndamento()
        {
            if (!UsuarioEstaLogado) return;

            var atualizarAndamentoAnuidadeCobranca = new AtualizarAndamentoAnuidadeCobrancaHub();
            atualizarAndamentoAnuidadeCobranca.IniciandoAtualizacaoAndamento();
            Thread.Sleep(2000);

            _anuidadeCobrancaApp.AtualizarAndamento(atualizarAndamentoAnuidadeCobranca.AtualizacaoAndamento, atualizarAndamentoAnuidadeCobranca.FimAtualizacaoAndamento, UsuarioLogado);
        }
    }
}