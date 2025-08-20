namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo4(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaInformarDadosPasso4(id);
            if (viewModel.EhValido) return View("~/Views/DividaAtiva/Administrativa/Passo4/InformacaoCDA.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo4(DividaAtivaFisicaPasso4ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.SalvarDadosPasso4(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo5", new { id = viewModel.DividaAtivaID });

            return View("~/Views/DividaAtiva/Administrativa/Passo4/InformacaoCDA.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterCDASistemaLegado(CDAGaleraPoco cdaGaleraPoco)
        {
            var viewModel = new DividaAtivaFisicaPasso4ViewModel { CertidoesDividaAtivaSistemaLegado = _cdaSistemaLegadoApp.ObterTodasPorNumeroProcessoCpfCnpjNumeroCertidao(cdaGaleraPoco) };
            return PartialView("~/Views/DividaAtiva/Administrativa/Passo4/_ResultadoPesquisaCDA.cshtml", viewModel);
        }
    }
}