namespace MVC.Controllers.Tarefa.Manutencao
{
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Tarefa.Manutencao;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Architecture;

    [Authorize]
    public partial class ConsultaTarefaController
    {
        [PermissaoAcesso("IndexDestino", controller)]
        public ActionResult IndexDestino()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDestinoTarefaViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller), Areas = areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID) };
            if (!viewModel.Areas.Any() || viewModel.Areas.Count != 1) return View("~/Views/Tarefa/Consulta/Destino/Index.cshtml", viewModel);

            viewModel.AreasFilhas = areaApp.ObterAreasFilhasQuePossuaTarefaDestino(viewModel.Areas.First().Value.StrToInt32());
            return View("~/Views/Tarefa/Consulta/Destino/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("IndexDestino", controller)]
        public ActionResult ConsultaDestinoTarefaPaginacao(ConsultaDestinoTarefaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaDestinoTarefaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Tarefa/Consulta/Destino/_ResultadoPesquisa.cshtml", viewModel);
        }

        [PermissaoAcesso("IndexDestino", controller)]
        public JsonResult Select2QueryObterAreasOrigemDestino(Select2Query query)
        {
            return Json(areaApp.ObterAreasOrigemTarefaPorDestino(query).Select(a => new Select2 { id = a.Value, text = a.Text }).ToList(), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("IndexDestino", controller)]
        public JsonResult ObterAreasFilhasDestino(int areaID)
        {
            return Json(areaApp.ObterAreasFilhasQuePossuaTarefaDestino(areaID).Select(a => new Select2 { id = a.Value, text = a.Text }).ToList(), JsonRequestBehavior.AllowGet);
        }
    }
}