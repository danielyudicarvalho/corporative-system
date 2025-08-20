namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Application.ViewModel.Cadastro.Cartorio;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;

    public partial class DividaAtivaAdministrativaController
    {
        [HttpPost, PermissaoAcesso("EnviarProcessoParaProtesto", controller)]
        public ActionResult EnviarProcessoParaProtesto(EnviarProcessoParaProtestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.EnviarParaProtesto(viewModel, UsuarioLogado);
            if (!_dividaAtivaAdmApp.Entidade.EhValido) return AlertErro(_dividaAtivaAdmApp.Entidade.ObterMensagens());

            EmiteMensagem(_dividaAtivaAdmApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Protesto));
        }

        [HttpPost, PermissaoAcesso("InformarDataPagamentoCartorio", controller)]
        public ActionResult InformarDataPagamentoCartorio(InformarDataPagamentoCartorioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.InformarDataPagamentoCartorio(viewModel, UsuarioLogado);
            if (!_dividaAtivaAdmApp.Entidade.EhValido) return AlertErro(_dividaAtivaAdmApp.Entidade.ObterMensagens());

            EmiteMensagem(_dividaAtivaAdmApp.Entidade.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Protesto));
        }

        [HttpPost, PermissaoAcesso("InformarDataProtesto", controller)]
        public ActionResult InformarDataProtesto(InformarCartorioDataProtestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _dividaAtivaAdmApp.InformarCartorioEDataProtesto(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Protesto));
        }


        [PermissaoAcesso("CancelarProtesto", controller)]
        public ActionResult CancelarProtesto(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _dividaAtivaAdmApp.CancelarProtesto(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(id, false, EAbaPainelVisualizacaoDividaAtiva.Protesto));
        }



        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirCartorio(CartorioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _cartorioApp.Inserir(viewModel, UsuarioLogado);
            return !viewModel.EhValido ? AlertErro(viewModel.ObterMensagens()) : null;
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterCartoriosSelec2()
        {
            return Json(_cartorioApp.ObterSelect2Ativos(), JsonRequestBehavior.AllowGet);
        }
    }
}