namespace MVC.Controllers.Reuniao.Votacao
{
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [PermissaoAcesso("ReordenarItemOuSubitem", controller)]
        public ActionResult MoverItemOuSubitemParaCima(Guid codigo, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.MoverItemOuSubitemParaCima(codigo, reuniaoItemID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }

        [PermissaoAcesso("ReordenarItemOuSubitem", controller)]
        public ActionResult MoverItemOuSubitemParaBaixo(Guid codigo, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.MoverItemOuSubitemParaBaixo(codigo, reuniaoItemID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }
    }
}