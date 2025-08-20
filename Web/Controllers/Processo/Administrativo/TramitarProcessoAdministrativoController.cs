namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo;
    using System.Web.Mvc;
    using System.Linq;
    using Architecture;

    public partial class ProcessoAdministrativoController
    {
        [HttpGet, PermissaoAcesso("Tramitar", controller)]
        public ActionResult PrepararTramite(int id, int areaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new TramitarProcessoAdmViewModel { ProcessoAdministrativoID = id, Areas = _areaApp.ObterAreasAtivasDiferenteDaAreaID(areaID) };
            return PartialView("~/Views/Processo/Administrativo/Tramitar/_TramitarModal.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Tramitar", controller)]
        public ActionResult Tramitar(TramitarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.Tramitar(viewModel, UsuarioLogado);
            if (!_processoAdministrativoApp.Entidade.EhValido) return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            viewModel.Areas = _areaApp.ObterAreasAtivasDiferenteDaAreaID(viewModel.AreaOrigemID ?? 0);
            return PartialView("~/Views/Processo/Administrativo/Tramitar/_TramitarModal.cshtml", viewModel);
        }

        [PermissaoAcesso("Tramitar", controller)]
        public ActionResult ObterUsuarios(int areaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new TramitarProcessoAdmViewModel { Usuarios = _usuarioApp.ObterUsuariosLotadosNaArea(areaID).ToList() };
            return PartialView("~/Views/Processo/Administrativo/Tramitar/_Usuarios.cshtml", viewModel);
        }
    }
}