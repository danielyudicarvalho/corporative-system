namespace MVC.Controllers.Reuniao.Votacao
{
    using Application.ViewModel.Reuniao.Votacao;
    using Architecture;
    using System;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [PermissaoAcesso("PedidoVistas", controller)]
        public ActionResult CarregarModalPedirVistas(Guid codigo, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterItemParaPedirVistas(codigo, reuniaoItemID);
            if (viewModel.EhValido) return PartialView("~/Views/Reuniao/Votacao/PedirVistas/_Form.cshtml", viewModel);

            return AlertErro(viewModel.ObterMensagens());
        }

        [HttpPost, PermissaoAcesso("PedidoVistas", controller)]
        public ActionResult PedirVistas(PedirVistasReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelVisualizar = _reuniaoApp.PedirVistas(viewModel, UsuarioLogado);
            if (!viewModelVisualizar.EhValido) return AlertErro(viewModelVisualizar.ObterMensagens());

            EmiteMensagem(viewModelVisualizar.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModelVisualizar));
        }

        [HttpPost, PermissaoAcesso("PedidoVistas", controller)]
        public ActionResult RemoverPedidoVistas(Guid codigo, int reuniaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.RemoverPedidoVistas(codigo, reuniaoItemID, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/_Itens.cshtml", ConfigurarViewModelVisualizar(viewModel));
        }
    }
}