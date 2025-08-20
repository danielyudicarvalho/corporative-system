namespace MVC.Controllers.Tarefa.Apontamento
{
    using System.Linq;
    using System.Web.Mvc;
    using Application.ViewModel.Tarefa.Apontamento;
    using Architecture;
    public partial class ApontamentoController
    {
        [PermissaoAcesso("Index", Controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            
            var valor = Request.QueryString["m"];
            var viewModel = new PesquisaApontamentoViewModel
            {
                PesquisaRedirecionada = valor != null && (valor == "s" || valor == "n"),
                MinhasOcorrencias = valor == null || valor != "n",
                PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller),
                Areas =  areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID)  
            };

            if (viewModel.Areas.Any() && viewModel.Areas.Count == 1)
                viewModel.AreasFilhas = areaApp.ObterAreasFilhasAtivas(int.Parse(viewModel.Areas.First().Value));

            return View("~/Views/Tarefa/Apontamento/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", Controller)]
        public ActionResult PesquisaApontamento(PesquisaApontamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Tarefa/Apontamento/Manutencao/_ResultadoPesquisa.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Index", Controller)]
        public JsonResult ObterAreasFilhas(int areaID)
        {
            return Json(areaApp.ObterAreasFilhasAtivasSelect2(areaID, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }

        private PesquisaApontamentoViewModel Consulta(PesquisaApontamentoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = consultaApontamentoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller);
            return viewModel;
        }
    }
}