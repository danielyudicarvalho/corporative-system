namespace MVC.Controllers.Anuidade.Cobranca
{
    using Architecture;
    using System.Web.Mvc;

    public partial class AnuidadeCobrancaController
    {
        [HttpPost, PermissaoAcesso("EncaminharParaDivida", controller)]
        public ActionResult EncaminharParaDivida(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _anuidadeCobrancaApp.EncaminharParaDivida(id, UsuarioLogado);

            EmiteMensagem(viewModelVisualizar.ObterMensagens(), true);
            return PartialView("~/Views/Anuidade/Cobranca/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModelVisualizar));
        }
    }
}