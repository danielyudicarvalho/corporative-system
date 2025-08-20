namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using System.Linq;
    using Application.ViewModel.DividaAtiva.Administrativa.TermoConfissao;
    using Architecture;
    using System.Web.Mvc;
    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarProcessoDividaAtivaTermo", controller)]
        public ActionResult ListarTermosRescindidos()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var listaViewModel = _gerarProcessoDividaAtivaTermoApp.ObterTodosTermosDeConfissaoComSituacaoRescindidoNaFaseAdministrativa();

            if (TempData["DividaID"] is int && !listaViewModel.Any())
                RedirectToAction("Visualizar", new {id = TempData["DividaID"]});

            return View("~/Views/DividaAtiva/Administrativa/TermoConfissao/Lista.cshtml", listaViewModel);
        }

        [PermissaoAcesso("GerarProcessoDividaAtivaTermo", controller)]
        public ActionResult GerarProcessoDividaAtivaTermo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _gerarProcessoDividaAtivaTermoApp.ObterPorIDParaGerarDividaAtiva(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            viewModel = _gerarProcessoDividaAtivaTermoApp.CalcularValorDevido(viewModel);
            return View("~/Views/DividaAtiva/Administrativa/TermoConfissao/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarProcessoDividaAtivaTermo", controller)]
        public ActionResult GerarProcessoDividaAtivaTermo(GerarProcessoDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel =_gerarProcessoDividaAtivaTermoApp.Gerar(viewModel.DividaAtivaTermoConfissaoID, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido)
                return View("~/Views/DividaAtiva/Administrativa/TermoConfissao/Gerar.cshtml", viewModel);

            TempData["DividaID"] = viewModel.DividaID;

            return RedirectToAction("ListarTermosRescindidos");
        }
    }
}