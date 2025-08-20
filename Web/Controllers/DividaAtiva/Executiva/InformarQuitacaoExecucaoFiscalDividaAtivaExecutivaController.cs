namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Architecture;
    using System.Web.Mvc;
    using Application.ViewModel.DividaAtiva.Executiva;
    public partial class DividaAtivaExecutivaController
    {
        [HttpPost, PermissaoAcesso("InformarQuitacaoAcao", controller)]
        public ActionResult InformarQuitacaoAcao(InformarQuitacaoExecucaoFiscalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.InformarQuitacaAcao(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, true));
        }
    }
}