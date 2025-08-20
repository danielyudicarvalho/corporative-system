namespace MVC.Controllers.Tarefa.Manutencao
{
    using Application.ViewModel.Relatorios;
    using System.Linq;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Tarefa.Manutencao;
    using Domain.Logic.Entities;
    using Application.Interfaces.Modules.Tarefa;
    using Architecture;

    [Authorize]
    public partial class ConsultaTarefaController : BaseController
    {
        private readonly IConsultaDestinoTarefaApplication consultaDestinoTarefaApp;
        private readonly IAreaApplication areaApp;
        private readonly ITarefaApplication tarefaApp;
        private const string controller = "ConsultaTarefa";

        public ConsultaTarefaController(IConsultaDestinoTarefaApplication consultaDestinoTarefaApp, IAreaApplication areaApp, ITarefaApplication tarefaApp)
        {
            this.consultaDestinoTarefaApp = consultaDestinoTarefaApp;
            this.areaApp = areaApp;
            this.tarefaApp = tarefaApp;
        }

        [HttpGet, PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
          var viewModel =   tarefaApp.ObterPorIDParaVisualizar(id);
            if (viewModel.EhValido)
            {
                return View("~/Views/Tarefa/Visualizar.cshtml",viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("IndexDestino");
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterAreasOrigem(int areaID)
        {
            var area = areaApp.ObterAreasOrigemTarefaPorDestino(new Select2Query {campoFiltro = areaID.ToString()});
            return Json(area.Any() ? area : Enumerable.Empty<SelectListItem>(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterAreasFilhas(int areaID)
        {
            var areas = areaApp.ObterAreasFilhasAtivas(areaID);
            return Json(areas.Any()  ? areas : Enumerable.Empty<SelectListItem>(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdf", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirPdf(int id)
        {
           return new EmitirRelatorio(tarefaApp.EmitirRelatorioTarefa(id));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirApontamento()
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfApontamento")));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirPdfApontamento()
        {
           return  new EmitirRelatorio(tarefaApp.EmitirRelatorioApontamento(UsuarioLogado));

        }
    }
}