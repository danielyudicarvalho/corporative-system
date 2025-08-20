namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Application.ViewModel.DividaAtiva.TermoConfissao;
    using System.Web.Mvc;
    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("Gerar2ViaBoletoCobranca", controller)]
        public ActionResult Gerar2ViaBoletoCobranca(Gerar2ViaBoletoTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            viewModel = dividaAtivaTermoConfissaoApp.Gerar2ViaBoleto(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/DividaAtiva/TermoConfissao/Visualizar/_Parcelas.cshtml",PrepararVisualizacao(viewModel.DividaAtivaTermoConfissaoID));

        }

        [PermissaoAcesso("GerarBoletoCobranca", controller)]
        public ActionResult GerarBoletoCobranca(int id, int parcela)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var viewModel = dividaAtivaTermoConfissaoApp.GerarBoleto(id,parcela,UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/DividaAtiva/TermoConfissao/Visualizar/_Parcelas.cshtml", PrepararVisualizacao(id));
        }

        [PermissaoAcesso("GerarBoletoCobrancaIndependenteDaParcelaAnterior", controller)]
        public ActionResult GerarBoletoCobrancaIndependenteDaParcelaAnterior(int id, int parcela)
        {
            if (!UsuarioEstaLogado) return UsuarioNaoEstaLogado();

            var viewModel = dividaAtivaTermoConfissaoApp.GerarBoletoIndependenteDaParcelaAnterior(id, parcela, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/DividaAtiva/TermoConfissao/Visualizar/_Parcelas.cshtml", PrepararVisualizacao(id));
        }

        [PermissaoAcesso("GerarBoletoUnificado", controller)]
        public ActionResult GerarBoletoUnificado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = dividaAtivaTermoConfissaoApp.ObterParaGerarBoletoUnificado(id, UsuarioLogado);

            if (viewModel.EhValido)
                return View("~/Views/DividaAtiva/TermoConfissao/Boleto/BoletoUnificado.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaTermoConfissaoID });

        }

        [HttpPost, PermissaoAcesso("GerarBoletoUnificado", controller)]
        public ActionResult GerarBoletoUnificado(GerarBoletoUnificadoTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = dividaAtivaTermoConfissaoApp.GerarBoletoUnificado(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaTermoConfissaoID });  
            
            var viewRetorno = dividaAtivaTermoConfissaoApp.ObterParaGerarBoletoUnificado(viewModel.DividaAtivaTermoConfissaoID, UsuarioLogado);
            viewRetorno.Parcela = viewModel.Parcela;
            viewRetorno.DataVencimento = viewModel.DataVencimento;

            return View("~/Views/DividaAtiva/TermoConfissao/Boleto/BoletoUnificado.cshtml", viewRetorno);
        }
    }
}