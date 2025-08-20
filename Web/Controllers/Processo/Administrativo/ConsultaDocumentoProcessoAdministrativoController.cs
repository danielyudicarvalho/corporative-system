namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.Manutencao.Documento;
    using Architecture;
    using Commons.Util.PDF;
    using Domain.Logic.Entities;
    using Newtonsoft.Json;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [PermissaoAcesso("ConsultaDocumentoPorMetadado", controller)]
        public ActionResult ConsultaDocumentoPorMetadado()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Administrativo/Manutencao/ConsultaDocumentoPorMetadado/Index.cshtml", new ConsultaConsultaDocumentoPorMetadadoViewModel());
        }

        [PermissaoAcesso("ConsultaDocumentoPorMetadado", controller)]
        public JsonResult Select2QueryDocumentoMetadado(Select2Query query)
        {
            return Json(_documentoApp.ObterDocumentosAtivosSelect2Query(query, UsuarioLogado.UsuarioID), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("ConsultaDocumentoPorMetadado", controller)]
        public ActionResult ConsultaDocumentoPorMetadadoPaginacao(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Documento = viewModel.Documento ?? JsonConvert.DeserializeObject<DocumentoPorMetadadoViewModel>(viewModel.DocumentoStr);
            return PartialView("~/Views/Processo/Administrativo/Manutencao/ConsultaDocumentoPorMetadado/_ResultadoPaginacao.cshtml", ConsultaDocumentoPorMetadado(viewModel));
        }

        [PermissaoAcesso("ConsultaDocumentoPorMetadado", controller)]
        public ActionResult CarregarDocumento(int? id)
        {
            var viewModel = new ConsultaConsultaDocumentoPorMetadadoViewModel
            {
                DocumentoID = id,
                Documento = id.HasValue ? _documentoApp.ObterDocumentoPorMetadado(id.Value) : null
            };
            return PartialView("~/Views/Processo/Administrativo/Manutencao/ConsultaDocumentoPorMetadado/_Index.cshtml", viewModel);
        }

        [PermissaoAcesso("ConsultaDocumentoPorMetadado", controller)]
        public ActionResult VisualizarDocumentoConsultaDocumentoPorMetadado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAdmDocumento = _processoAdmDocumentoApp.ObterParaVisualizar(id, UsuarioLogado);
            if (processoAdmDocumento.EhValido) return RedirectToAction("ImagemOuPdfPorArquivoID", "Anexo", new { arquivoID = processoAdmDocumento.SumarioAnexoArquivoID });

            AdicionarPDFNaSessao(File(processoAdmDocumento.ObterMensagensPorExtenso().TextoParaPdf(), "application/pdf"));
            return PartialView("_ImprimirRelatorio");
        }

        private ConsultaConsultaDocumentoPorMetadadoViewModel ConsultaDocumentoPorMetadado(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaProcessoAdmDocumentoApp.ConsultaDocumentoPorMetadadoPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}