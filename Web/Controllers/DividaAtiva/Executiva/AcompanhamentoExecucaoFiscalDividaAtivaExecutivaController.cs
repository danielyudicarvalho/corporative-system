namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva.Acompanhamento;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Web.Mvc;

    public partial class DividaAtivaExecutivaController
    {
        [HttpGet, PermissaoAcesso("Acompanhamento", controller)]
        public ActionResult Acompanhamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AcompanhamentoExecucaoFiscalViewModel { DividaAtivaCobrancaExecucaoFiscalID = id };
            return View("~/Views/DividaAtiva/Executiva/Acompanhamento/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Acompanhamento", controller)]
        public ActionResult Acompanhamento(AcompanhamentoExecucaoFiscalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.NovoAcompanhamento(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return null;
        }

        [PermissaoAcesso("CancelarAcompanhamento", controller)]
        public ActionResult CancelarAcompanhamento(CancelarAcompanhamentoExecucaoFiscalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.CancelarAcompanhamento(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Executiva/Visualizar/_Acompanhamentos.cshtml", PrepararVisualizacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, true));
        }

        [PermissaoAcesso("Acompanhamento", controller)]
        public ActionResult ObterMetadados(ETipoAcompanhamentoAcaoExecucaoFiscal tipo)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var documento = _execucaoFiscalAcompanhamentoTipoApp.ObterAtivasPorTipo(tipo);
            var viewModel = new AcompanhamentoExecucaoFiscalViewModel(documento);
            return PartialView("~/Views/DividaAtiva/Executiva/Acompanhamento/_Itens.cshtml", viewModel);
        }
    }
}