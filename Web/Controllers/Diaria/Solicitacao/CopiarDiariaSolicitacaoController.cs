namespace MVC.Controllers.Diaria.Solicitacao
{
    using Architecture;
    using System.Web.Mvc;
    public partial class DiariaSolicitacaoController
    {
        [PermissaoAcesso("Copiar", Controller)]
        public ActionResult Copiar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _diariaSolicitacaoApp.Copiar(id,UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            return RedirectToAction("Passo1",new {id = viewModel.DiariaSolicitacaoID});
        }
    }
}