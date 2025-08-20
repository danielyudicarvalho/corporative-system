namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaExecutivaController
    {
        [HttpPost, PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult GerarBoleto(Gerar2ViaBoletoDividaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _cobrancaExecucaoFiscalApp.GerarBoleto(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/Pagamento/_Pagamento.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, true));
        }


        [HttpPost, PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult GerarBoletoHonorariosSucumbencia(Gerar2ViaBoletoDividaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _cobrancaExecucaoFiscalApp.GerarBoletoHonorariosSucumbencia(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/Pagamento/_Pagamento.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, true));
        }

        [HttpPost, PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult Gerar2ViaBoletoCobranca(Gerar2ViaBoletoDividaExecutivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.Gerar2ViaBoletoCobranca(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/Pagamento/_Pagamento.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, true));
        }

        [HttpPost, PermissaoAcesso("CancelarPagamento", controller)]
        public ActionResult CancelarPagamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _cobrancaExecucaoFiscalApp.CancelarPagamento(id, UsuarioLogado);
            EmiteMensagem(_cobrancaExecucaoFiscalApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, true));
        }
    }
}