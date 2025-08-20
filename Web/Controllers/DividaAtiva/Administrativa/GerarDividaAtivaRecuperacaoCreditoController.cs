namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("GerarProcessoDividaAtivaRC", controller)]
        public ActionResult ListarRecuperacaoCredito()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var listaViewModel = _recuperacaoCreditoApp.ObterTodasComSituacaoEncaminharParaDividaAtiva();

            return View("~/Views/DividaAtiva/Administrativa/RecuperacaoCredito/Lista.cshtml", listaViewModel);
        }

        [PermissaoAcesso("GerarProcessoDividaAtivaRC", controller)]
        public ActionResult GerarProcessoDividaAtivaRC(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _recuperacaoCreditoApp.ObterPorIDParaGerarDividaAtiva(id, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Index");
            }
            //viewModel = _gerarProcessoDividaAtivaRecuperacaoCreditoApp.CalcularValorDevido(viewModel);
            return View("~/Views/DividaAtiva/Administrativa/RecuperacaoCredito/Gerar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarProcessoDividaAtivaRC", controller)]
        public ActionResult GerarProcessoDividaAtivaRC(GearProcessoDividaAtivaRCViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _gerarProcessoDividaAtivaRecuperacaoCreditoApp.Gerar(viewModel.RecuperacaoCreditoID, UsuarioLogado);
            EmiteMensagem(_gerarProcessoDividaAtivaRecuperacaoCreditoApp.Entidade.ObterMensagens());

            if (!_gerarProcessoDividaAtivaRecuperacaoCreditoApp.Entidade.EhValido)
                return View("~/Views/DividaAtiva/Administrativa/RecuperacaoCredito/Gerar.cshtml", viewModel);

            return RedirectToAction("ListarRecuperacaoCredito");
        }
    }
}