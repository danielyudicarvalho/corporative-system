namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo;
    using System.Web.Mvc;
    using Architecture;
    using System.Linq;
    using Domain.Logic.Entities;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("Atribuir", controller)]
        public JsonResult ObterUsuariosLotadosNaAreaParaAtribuicao(int id, int areaID)
        {
            var usuarios = Enumerable.Empty<Select2>();

            if (UsuarioEstaLogado)
                usuarios = _usuarioApp.ObterUsuariosLotadosNaAreaSelectList(areaID).Select(x => new Select2 { id = x.Value, text = x.Text });

            return Json(usuarios, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Atribuir", controller)]
        public ActionResult Atribuir(AtribuirProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.Atribuir(viewModel, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido) return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(_processoAdministrativoApp.Entidade.ProcessoAdministrativoID));
        }
    }
}