namespace MVC.Controllers.Cadastro.Arquivo.Documento
{
    using Application.ViewModel.Cadastro.Arquivo.Documento.Manutencao;
    using Architecture;
    using System.Web.Mvc;

    public partial class DocumentoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaDocumentoViewModel
            {
                Servicos = _servicoApp.ObterServicosNoDocumento(),
                Areas = _servicoApp.ObterAreasDeServicosNoDocumento(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            return View("~/Views/Cadastro/Arquivo/Documento/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaDocumentoPaginacao(ConsultaDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Cadastro/Arquivo/Documento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ConsultaDocumentoViewModel Consulta(ConsultaDocumentoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaDocumentoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}