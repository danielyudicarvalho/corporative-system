namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo6(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmFisicaApp.ObterParaInformarDadosPasso6(id);
            if (viewModel.EhValido || _dividaAtivaAdmFisicaApp.JaCadastrouOSegundoPasso(id))
            {
                viewModel.Cartorios = _cartorioApp.ObterSelectListAtivos();
                return View("~/Views/DividaAtiva/Administrativa/Passo6/InformacaoProtesto.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");

        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Passo6(DividaAtivaFisicaPasso6ViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmFisicaApp.SalvarDadosPasso6(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Passo7", new { id = viewModel.DividaAtivaID });

            viewModel.Cartorios = _cartorioApp.ObterSelectListAtivos();

            return View("~/Views/DividaAtiva/Administrativa/Passo6/InformacaoProtesto.cshtml", viewModel);
        }
    }
}