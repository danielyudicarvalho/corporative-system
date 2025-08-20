using System.Web.Mvc;
using Application.Interfaces.Modules.Administracao.Area;
using Application.Interfaces.Modules.Tarefa.Manutencao;
using Application.ViewModel.Tarefa.Manutencao;
using Domain.Logic.Entities;
using MVC.Architecture;

namespace MVC.Controllers.Tarefa.Manutencao
{
    public class ConsultaOrigemTarefaController : BaseController
    {
        private const string controller = "ConsultaOrigemTarefa";
        private readonly IConsultaOrigemTarefaApplication consultaApp;
        private readonly IAreaApplication areaApp;

        public ConsultaOrigemTarefaController(IConsultaOrigemTarefaApplication consultaApp, IAreaApplication areaApp)
        {
            this.consultaApp = consultaApp;
            this.areaApp = areaApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {

            var view = new ConsultaTarefaViewModel
            {
                AreasOrigem = areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID)
            };


            return View("~/Views/Tarefa/Consulta/Origem/Index.cshtml",view);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaTarefaViewModel viewModel)
        {
            viewModel = consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Tarefa"));
            viewModel.UsuarioLogado = UsuarioLogado;

            return PartialView("~/Views/Tarefa/Consulta/Origem/_ResultadoPesquisa.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryObterDestino(Select2Query query)
        {
            return Json(areaApp.ObterAreasDestinoTarefa(query), JsonRequestBehavior.AllowGet);
        }

    }
}