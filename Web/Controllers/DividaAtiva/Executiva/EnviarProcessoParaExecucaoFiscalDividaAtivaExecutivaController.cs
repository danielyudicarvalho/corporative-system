namespace MVC.Controllers.DividaAtiva.Executiva
{
    using Application.ViewModel.DividaAtiva.Executiva.Envio;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaExecutivaController
    {
        [PermissaoAcesso("EnviarProcessoParaExecucaoFiscal", controller)]
        public ActionResult SelecionarExecutadoParaEnvio()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Executiva/Envio/SelecionarExecutado/Selecionar.cshtml", new ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel());
        }

        [HttpPost, PermissaoAcesso("EnviarProcessoParaExecucaoFiscal", controller)]
        public ActionResult PesquisarExecutadosParaEnvio(ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _consultaExecutadosParaEnvioDividaAtivaExecutivaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/DividaAtiva/Executiva/Envio/SelecionarExecutado/_ResultadoPaginacao.cshtml", viewModel);
        }

        [PermissaoAcesso("EnviarProcessoParaExecucaoFiscal", controller)]
        public ActionResult EnviarProcessoParaExecucaoFiscal(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/DividaAtiva/Executiva/Envio/Enviar.cshtml", _consultaExecutadosParaEnvioDividaAtivaExecutivaApp.ObterParaEnviarProcessoParaExecucaoFiscal(id));
        }

        [HttpPost, PermissaoAcesso("EnviarProcessoParaExecucaoFiscal", controller)]
        public ActionResult EnviarProcessoParaExecucaoFiscal(EnviarProcessoExecucaoFiscalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _cobrancaExecucaoFiscalApp.EnviarProcessoParaExecucaoFiscal(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/DividaAtiva/Executiva/Envio/Enviar.cshtml", viewModel);
        }
    }
}