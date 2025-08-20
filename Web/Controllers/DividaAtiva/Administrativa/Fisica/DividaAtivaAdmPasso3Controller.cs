namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo3(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaInformarDadosPasso3(id);
            if (viewModel.EhValido) return View("~/Views/DividaAtiva/Administrativa/Passo3/InformacaoCartaCobranca.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");

        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo3(DividaAtivaFisicaPasso3ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.SalvarDadosPasso3(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo4", new { id = viewModel.DividaAtivaID });

            return View("~/Views/DividaAtiva/Administrativa/Passo3/InformacaoCartaCobranca.cshtml", viewModel);
        }
    }
}