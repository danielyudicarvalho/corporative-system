namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo.Administrativo;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Helpers.ProcessoAdministrativo;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    public partial class ProcessoAdministrativoController
    {
        private string UrlConsultaDocumento => $"{WebConfig.EnderecoDaAplicacao}/ConsultaPublica/ValidarDocumentoProcessoAdministrativo?codigoVerificador=";

        [HttpGet, PermissaoAcesso("Anexar", controller)]
        public ActionResult Anexar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Anexo = null;

            var viewModel = _processoAdmDocumentoApp.ObterParaAnexarDocumento(id, UsuarioLogado);

            if (viewModel == null) return RedirectToAction("Index");

            ConfigurarViewModel(ref viewModel);

            return View("~/Views/Processo/Administrativo/Documento/Anexar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Anexar", controller)]
        public ActionResult Anexar(DocumentoAnexoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = Anexo;
            _processoAdmDocumentoApp.AnexarDocumento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            if (!_processoAdmDocumentoApp.Entidade.EhValido)
                return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens());
            Anexo = null;
            return null;
        }

        [PermissaoAcesso("Anexar", controller)]
        public ActionResult ObterMetadados(int documentoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var documento = _documentoApp.ObterPorID(documentoID);

            var viewModel = new DocumentoAnexoProcessoAdmViewModel(documento);

            return PartialView("~/Views/Processo/Administrativo/Documento/_Metadados.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AnexarProcesso", controller)]
        public ActionResult AnexarProcesso(AnexarRelacionarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

           viewModel =  _processoAdministrativoApp.AnexarProcesso(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            var visualizarViewModel = PrepararVisualizacao(viewModel.ProcessoAdministrativoID);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", visualizarViewModel);
        }

        [PermissaoAcesso("RemoverProcessoAnexo", controller)]
        public ActionResult RemoverProcessoAnexo(AnexarRelacionarProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdministrativoApp.RemoverProcessoAnexo(viewModel, UsuarioLogado);

            if (!viewModel.EhValido)
                return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens(), true);

            var visualizarViewModel = PrepararVisualizacao(viewModel.ProcessoAdministrativoID);

            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", visualizarViewModel);
        }

        [PermissaoAcesso("ExcluirDocumento", controller)]
        public ActionResult ExcluirDocumento(int id, int processoDocumentoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdmDocumentoApp.ExcluirDocumento(id, processoDocumentoID, UsuarioLogado);
            if (!_processoAdmDocumentoApp.Entidade.EhValido)
                return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());

            return Json(new { Status = "OK", Mensagem = _processoAdmDocumentoApp.Entidade.ObterMensagensPorExtenso()}, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("ExcluirDocumento", controller)]
        public ActionResult ExcluirDocumentoEmEdicao(ProcessoAdmDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAdmDocumentoApp.ExcluirDocumento(viewModel.ProcessoAdministrativoID, viewModel.ProcessoAdmDocumentoID, UsuarioLogado);
            if (!_processoAdmDocumentoApp.Entidade.EhValido) return AlertErro(_processoAdmDocumentoApp.Entidade.ObterMensagens());

            EmiteMensagem(_processoAdmDocumentoApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }

        [HttpPost, PermissaoAcesso("Anexar", controller)]
        public virtual JsonResult Upload()
        {
            var arquivos = Request.Files;
            if (arquivos != null && arquivos.Count > 0)
            {
                var arquivo = arquivos[0];
                if (arquivo != null)
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var nomes = arquivo.FileName.Split('\\');
                        Anexo = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                    }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet, PermissaoAcesso("NovoDocumento", controller)]
        public ActionResult NovoDocumento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmDocumentoApp.ValidarParaIncluirOuEditarDocumento(id, UsuarioLogado, null);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id });

            return View("~/Views/Processo/Administrativo/Documento/NovoOuAlterar.cshtml", new AlterarOuIncluirDocumentoProcessoAdmViewModel { ProcessoAdministrativoID = id, NumeroProtocoloFormatado = viewModel.NumeroProtocoloFormatado });
        }

        [HttpGet, PermissaoAcesso("NovoDocumento", controller)]
        public ActionResult AlterarDocumento(int id, int processoAdmDocumentoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmDocumentoApp.ValidarParaIncluirOuEditarDocumento(id, UsuarioLogado, processoAdmDocumentoID);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id });

            return View("~/Views/Processo/Administrativo/Documento/NovoOuAlterar.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("NovoDocumento", controller)]
        public ActionResult NovoOuAlterar(AlterarOuIncluirDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = viewModel.ProcessoAdmDocumentoID == 0 ? _processoAdmDocumentoApp.NovoDocumento(viewModel, UsuarioLogado) : _processoAdmDocumentoApp.AlterarDocumento(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdministrativoID });

            return View("~/Views/Processo/Administrativo/Documento/NovoOuAlterar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("FinalizarDocumento", controller)]
        public ActionResult FinalizarDocumento(ProcessoAdmDocumentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAdmDocumentoApp.FinalizarDocumento(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_Visualizar.cshtml", PrepararVisualizacao(viewModel.ProcessoAdministrativoID));
        }

        [PermissaoAcesso("GerarPdf", controller)]
        public ActionResult GerarPdf(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAdmLogGeracaoPdfApp.ValidarParaGerarPdfDoProcesso(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAdministrativoID });
            viewModel.UsuarioLogado = UsuarioLogado;

            return View("~/Views/Processo/Administrativo/Documento/GerarPdf.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarPdf", controller)]
        public ActionResult GerarPdf(ProcessoAdmLogGeracaoPdfViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAdmLogGeracaoPdfViewModel = _processoAdmLogGeracaoPdfApp.ValidarParaGerarPdfDoProcesso(viewModel.ProcessoAdministrativoID, UsuarioLogado);
            if (!processoAdmLogGeracaoPdfViewModel.EhValido) return AlertErro(processoAdmLogGeracaoPdfViewModel.ObterMensagens());

            viewModel.EstadoValidoGerarPdf();
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel = ProcessoAdministrativoHelper.GerarCapaAssinaturasCienciasDocumentosTexto(viewModel, _processoAdmLogGeracaoPdfApp, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            var log = _processoAdmLogGeracaoPdfApp.GerarLogGeracaoPdf(viewModel, UrlConsultaDocumento, UsuarioLogado);
            if (!log.EhValido) return AlertErro(log.ObterMensagens());

            AdicionarPDFNaSessao(File(log.NovoPdf, "application/pdf"));
            return PartialView("_ImprimirRelatorio");
        }



        [PermissaoAcesso("GerarPdf", controller)]
        public PartialViewResult ObterDocumentosAtivosPorVolumeGerarPdf(int id, int volumeID)
        {

            if (!UsuarioEstaLogado) return null;

            var viewModel = _processoAdmLogGeracaoPdfApp.ObterDocumentosAtivosPorVolume(id,volumeID,UsuarioLogado);

            if (viewModel == null) return null;

            return PartialView("~/Views/Processo/Administrativo/Documento/_DocumentosGerarPdf.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult GerarPdfDocumentoTextoComCabecalhoCREA(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfDocumentoTextoComCabecalhoCREA", new { id })));
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ImprimirPdfDocumentoTextoComCabecalhoCREA(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_processoAdmLogGeracaoPdfApp.ProcessoAdmDocumentoEhTexto(id))
                return File("Somente documentos gerados pelo sistema podem ser impressos!".TextoParaPdf(), "application/pdf");

            var documento = _processoAdmDocumentoApp.ObterPorID(id);
            var processoAdmDocumentoTexto = new DocumentoPdf
            {
                Arquivo = new EmitirRelatorio(_processoAdmLogGeracaoPdfApp.EmitirRelatorioProcessoAdmDocumentoTexto(id)).ObtemRelatorioBinario(),
                CodigoVerificador = documento.CodigoVerificador,
                Data = documento.DataCadastro,
                Usuario = documento.UsuarioFinalizacao?.Nome ?? documento.UsuarioCadastro.Nome,
                DocumentoID = documento.ProcessoAdmDocumentoID,
                TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
            };

            var pdf = PdfHelper.MergePdfs(UrlConsultaDocumento, new List<DocumentoPdf> { processoAdmDocumentoTexto });
            pdf = pdf ?? "Não foi possível gerar o pdf!".TextoParaPdf();
            return File(pdf, "application/pdf");
        }

        private NovoAnexoViewModel Anexo
        {
            get
            {
                var anx = TempData["AnexoProcessoAdm"];
                return (anx != null ? (NovoAnexoViewModel)TempData["AnexoProcessoAdm"] : null);
            }
            set { TempData["AnexoProcessoAdm"] = value; }
        }
        private void ConfigurarViewModel(ref DocumentoAnexoProcessoAdmViewModel viewModel)
        {
            viewModel.Documentos = _documentoApp.ObterSelectListItemsAtivosPorServicoID(viewModel.ServicoID);

            if (!viewModel.DocumentoID.HasValue) return;

            viewModel.ConfigurarMetadados(_documentoApp.ObterPorID(viewModel.DocumentoID.Value));
        }
    }
}