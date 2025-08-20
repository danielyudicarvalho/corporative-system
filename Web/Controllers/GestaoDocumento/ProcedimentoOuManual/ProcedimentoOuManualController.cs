using Application.Interfaces.Modules.Administracao.Servico;

namespace MVC.Controllers.GestaoDocumento.ProcedimentoOuManual
{
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.GestaoDocumento;
    using Architecture;
    using System.Web.Mvc;

    public partial class ProcedimentoOuManualController : BaseController
    {
        private const string controller = "ProcedimentoOuManual";
        private readonly IConsultaProcedimentoOuManualApplication _consultaApp;
        private readonly IAreaApplication _areaApp;
        private readonly IServicoApplication _servicoApp;
        private readonly IGeDocApplication _geDocApp;

        public ProcedimentoOuManualController(IConsultaProcedimentoOuManualApplication consultaApp, IAreaApplication areaApp, IServicoApplication servicoApp, IGeDocApplication geDocApp)
        {
            _consultaApp = consultaApp;
            _areaApp = areaApp;
            _servicoApp = servicoApp;
            _geDocApp = geDocApp;
        }

        [Authorize]
        public ActionResult ExibirGeDocAjudaPorServico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoDocumento/ProcedimentoOuManual/_GeDocAjudaPorServico.cshtml", _consultaApp.ObterProcedimentosOuManuaisPorServicoParaExibicaoDeAjuda(id, UsuarioLogado));
        }
    }
}