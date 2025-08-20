namespace MVC.Controllers.GestaoDocumento
{
    using Application.ViewModel.GestaoDocumento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class GeDocController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/GestaoDocumento/Manutencao/Index.cshtml", new ConsultaGeDocViewModel
            {
                Servicos = _servicoApp.ObterServicosUtilizadosNoGeDoc(),
                Areas = _areaApp.ObterAreasUtilizadasNoGeDoc(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaDocumentoPaginacao(ConsultaGeDocViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/GestaoDocumento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ConsultaGeDocViewModel Consulta(ConsultaGeDocViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}