namespace MVC.Controllers.DividaAtiva.Administrativa
{
    using Commons.Util;
    using Application.ViewModel.DividaAtiva.Administrativa;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Architecture;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class DividaAtivaAdministrativaController
    {
        [PermissaoAcesso("AlterarDataTermoInicial", controller)]
        public ActionResult AlterarDataTermoInicial(AlterarDataTermoInicialViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _dividaAtivaAdmApp.AlterarDataTermoInicial(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/DividaAtiva/Administrativa/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.DividaAtivaID, false, EAbaPainelVisualizacaoDividaAtiva.Histórico));
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult CalcularDataInicioJuros(string data, int qtdDias)
        {
            var novaData = data.StrToDateTimeNull();
            return Json(!novaData.HasValue || novaData == MinValue ? string.Empty : novaData.Value.AddDays(qtdDias).ToShortDateString(), JsonRequestBehavior.AllowGet);
        }
    }
}