namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaExecutivaController
    {
        [HttpPost, PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult AlterarSituacao(AlterarSituacaoCobrancaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.AlterarSituacao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());

            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, true));
        }
    }
}