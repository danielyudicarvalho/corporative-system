namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.Classificacao;
    using System.Web.Mvc;
    using Architecture;
    using System.Linq;
    using Domain.Logic.Entities;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("Classificar", controller)]
        public JsonResult ObterClassificacoesPorServicoID(int id)
        {
            var classificaceos = Enumerable.Empty<Select2>();

            if (UsuarioEstaLogado)
                classificaceos = _classificacaoProcessoAdmApp.ObterClassificacoesPorServicoID(id)?.Select(x => new Select2 { id = x.ClassificacaoProcessoAdmID, text = x.Descricao });

            return Json(classificaceos, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Classificar", controller)]
        public ActionResult Classificar(ClassificarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdministrativoApp.Classificar(viewModel, UsuarioLogado);

            if (!_processoAdministrativoApp.Entidade.EhValido) return AlertErro(_processoAdministrativoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdministrativoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(_processoAdministrativoApp.Entidade.ProcessoAdministrativoID));
        }
    }
}