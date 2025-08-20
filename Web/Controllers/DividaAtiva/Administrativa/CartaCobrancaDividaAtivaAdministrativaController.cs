namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [HttpGet, PermissaoAcesso("GerarCartaCobranca", controller)]
        public ActionResult GerarCartaCobranca(int id)
        {
            var viewModel = _dividaAtivaAdmApp.ObterParaGerarCartaCobranca(id, UsuarioLogado);
            if (viewModel.EhValido) return View("~/Views/DividaAtiva/Administrativa/Cobranca/Carta/Gerar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Carta_de_Cobrança });
        }

        [HttpPost, PermissaoAcesso("GerarCartaCobranca", controller), ValidateInput(false)]
        public ActionResult GerarCartaCobranca(GerarCartaCobrancaDividaAtivaViewModel viewModel)
        {
            _dividaAtivaAdmApp.GerarCartaCobranca(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaID, abaAtual = EAbaPainelVisualizacaoDividaAtiva.Carta_de_Cobrança });

            return View("~/Views/DividaAtiva/Administrativa/Cobranca/Carta/Gerar.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarCartaCobranca", controller)]
        public ActionResult InformarAnexoECriarVinculoDePostagemCartaCobranca(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AnexoCobrancaDividaAtivaViewModel { DividaAtivaID = id };
            viewModel = ObterBytesPdfCartaCobranca(viewModel);
            if (viewModel.EhValido) viewModel = _dividaAtivaAdmApp.InformarAnexoECriarVinculoDePostagemCartaCobranca(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Carta_de_Cobrança));
        }

        [PermissaoAcesso("CancelarCartaCobranca", controller)]
        public ActionResult CancelarCartaCobranca(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.CancelarCartaCobranca(id, UsuarioLogado);
            EmiteMensagem(_dividaAtivaAdmApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Carta_de_Cobrança));
        }

        private AnexoCobrancaDividaAtivaViewModel ObterBytesPdfCartaCobranca(AnexoCobrancaDividaAtivaViewModel viewModel)
        {
            try
            {
                viewModel.AdicionarRelatorio(new EmitirRelatorio(_dividaAtivaAdmApp.EmitirRelatorioCartaDeCobranca(viewModel.DividaAtivaID)).ObtemRelatorioBinario(), ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            }
            catch (Exception)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf da <strong>CDA</strong>!");
            }

            return viewModel;
        }
    }
}