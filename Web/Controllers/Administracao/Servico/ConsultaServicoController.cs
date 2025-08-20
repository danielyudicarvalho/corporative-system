namespace MVC.Controllers.Administracao.Servico
{
    using System.Web.Mvc;
    using Application.ViewModel.Administracao.Servico;
    using Architecture;
    public partial class ServicoController 
    {
        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            var viewModel = new PesquisaServicoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = areaApp.ObterAreasAtivasSelectList()
            };

            return View("~/Views/Administracao/Servico/Index.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult PesquisarServico(PesquisaServicoViewModel viewModel)
        {
            viewModel = consultaServicoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Administracao/Servico/_ResultadoPesquisaServicoMnt.cshtml", viewModel);
        }
    }
}