namespace MVC.Controllers.Reuniao.Votacao
{
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [HttpPost, PermissaoAcesso("RemoverIncluirItemSubitem", controller)]
        public ActionResult RemoverItemOuSubitem(Guid codigo, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.RemoverItemOuSubitem(codigo, reuniaoItemID, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [HttpPost, PermissaoAcesso("RemoverIncluirItemSubitem", controller)]
        public ActionResult ReativarItemOuSubitem(Guid codigo, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ReativarItemOuSubitem(codigo, reuniaoItemID, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }
    }
}