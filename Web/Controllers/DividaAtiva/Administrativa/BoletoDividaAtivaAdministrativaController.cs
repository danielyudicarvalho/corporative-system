namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.Financeiro;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarBoletoCobranca", controller)]
        public ActionResult GerarBoletoCobranca(GerarBoletoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.GerarBoletoCobranca(viewModel, UsuarioLogado);
            if (!_dividaAtivaAdmApp.Entidade.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Pagamento));
        }

        [HttpPost, PermissaoAcesso("GerarBoletoCobranca", controller)]
        public ActionResult Gerar2ViaBoletoCobranca(GerarBoletoDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.Gerar2ViaBoletoCobranca(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Pagamento));
        }

        [PermissaoAcesso("CancelarPagamento", controller)]
        public ActionResult CancelarPagamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.CancelarPagamento(id, UsuarioLogado);
            EmiteMensagem(_dividaAtivaAdmApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Pagamento));
        }
    }
}