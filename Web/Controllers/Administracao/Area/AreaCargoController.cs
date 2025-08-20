namespace MVC.Controllers.Administracao
{
    using Application.ViewModel.Administracao.Area;
    using Architecture;
    using System.Web.Mvc;
    public partial class AreaController
    {
        [HttpPost, PermissaoAcesso("InserirCargo", controller)]
        public ActionResult InserirCargo(InserirAreaCargoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vwRetorno = areaApp.InserirCargo(viewModel, UsuarioLogado);
           
            if (!vwRetorno.EhValido) return AlertErro(vwRetorno.ObterMensagens());

            EmiteMensagem(vwRetorno.ObterMensagens(), true);

            vwRetorno.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Area/Visualizar/_CargosAtivos.cshtml", vwRetorno);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CancelarCargo(int id, int cargoID)
        {
            var viewModel = areaApp.CancelarCargo(id,cargoID, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens(),true);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Area/Visualizar/_Cargos.cshtml", viewModel);
        }

        [PermissaoAcesso("InserirCargo", controller)]
        public JsonResult ObterCargosAtivosQueNaoEstaoVinculadosAreaSelect2(int areaID)
        {
            return Json(cargoApp.ObterCargosAtivosQueNaoEstaoVinculadosAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InserirCargo", controller)]
        public JsonResult ObterCargosAtivosSelect2()
        {
            return Json(cargoApp.ObterCargosAtivosSelect2(), JsonRequestBehavior.AllowGet);
        }


        [PermissaoAcesso("InserirCargo", controller)]
        public JsonResult ObterCargosAtivosPorAreaSelect2(int areaID)
        {
            return Json(cargoApp.ObterCargosAtivosPorAreaSelect2(areaID), JsonRequestBehavior.AllowGet);
        }



    }
}