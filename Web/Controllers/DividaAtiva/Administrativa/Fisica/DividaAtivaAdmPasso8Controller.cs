namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Concluir", controller)]
        public ActionResult Passo8(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaVisualizarPasso8(id);
            if (viewModel.EhValido) return View("~/Views/DividaAtiva/Administrativa/Passo8/Concluir.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");

        }

        [HttpPost, PermissaoAcesso("Concluir", controller)]
        public ActionResult Passo8(VisualizarDividaAtivaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.SalvarPasso8(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            viewModel = _dividaAtivaAdmFisicaApp.ObterParaVisualizarPasso8(viewModel.DividaAtivaID);
            return View("~/Views/DividaAtiva/Administrativa/Passo8/Concluir.cshtml", viewModel);
        }
    }
}