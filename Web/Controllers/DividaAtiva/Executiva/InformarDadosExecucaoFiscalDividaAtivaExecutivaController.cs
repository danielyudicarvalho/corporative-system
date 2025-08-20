namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.DividaAtiva.Executiva;
    public partial class DividaAtivaExecutivaController
    {

        [HttpGet, PermissaoAcesso("InformarDadosExecucaoFiscal", controller)]
        public ActionResult InformarDadosExecucaoFiscal(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

             var viewModel = _cobrancaExecucaoFiscalApp.ObterParaInformarDadosExecucaoFiscal(id);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel.Orgaos = _orgaoJulgadorApp.ObterSelectListAtivos();

            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/_ModalDadosExecucaoFiscal.cshtml", viewModel);
        }


        [HttpPost, PermissaoAcesso("InformarDadosExecucaoFiscal", controller)]
        public ActionResult InformarDadosExecucaoFiscal(InformarDadosExecucaoFiscalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.InformarDadosExecucaoFiscal(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

             return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID,true));
        }
    }
}