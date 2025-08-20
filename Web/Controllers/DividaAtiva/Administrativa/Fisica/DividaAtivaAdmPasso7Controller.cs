namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo7(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaInformarPagamento(id);

            if (!viewModel.EhValido && viewModel.DividaAtivaID == 0)
                return RedirectToAction("Index");

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/DividaAtiva/Administrativa/Passo7/InformarPagamento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo7(DividaAtivaFisicaPasso7ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.InformarPagamento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo8", new { id = viewModel.DividaAtivaID });

            return View("~/Views/DividaAtiva/Administrativa/Passo7/InformarPagamento.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public PartialViewResult ObterBoleto(string nossoNumero)
        {
            var boletoViewModel = _boletoApp.ObterPorNossoNumero(nossoNumero);
            return PartialView("~/Views/DividaAtiva/Administrativa/Passo7/_Boleto.cshtml", new DividaAtivaFisicaPasso7ViewModel { Boleto = boletoViewModel });
        }
    }
}