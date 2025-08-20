namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.ViewModel.Processo.Administrativo.ConsultaPublica;
    using Application.ViewModel.Processo.Administrativo.ConsultaPublica.Documento;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Helpers.ProcessoAdministrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ConsultaPublicaController
    {
        private string UrlConsultaDocumento => $"{WebConfig.EnderecoDaAplicacao}/ConsultaPublica/ValidarDocumentoProcessoAdministrativo?codigoVerificador=";

        public ActionResult ValidarDocumentoProcessoAdministrativo(string codigoVerificador)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/Documento/ValidarDocumento.cshtml", new ConsultaPublicaValidarDocumentoProcessoAdmViewModel
            {
                CodigoVerificador = codigoVerificador
            });
        }

        [HttpPost]
        public ActionResult ConsultaValidarDocumentoProcessoAdministrativo(ConsultaPublicaValidarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            if (viewModel == null) return RedirectToAction("ValidarDocumentoProcessoAdministrativo");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.EstadoValidoValidarDocumento();
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/Documento/_ResultadoValidarDocumento.cshtml", viewModel);

            var documento = _consultaPublicaDocumentoProcessoAdministrativoApp.ObterDocumentoPorCodigoVerificador(viewModel.CodigoVerificador);
            if (!documento.EhValido)
            {
                EmiteMensagem(documento.ObterMensagens());
                return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/Documento/_ResultadoValidarDocumento.cshtml", viewModel);
            }

            try
            {
                var processoAdmLogGeracaoPdfViewModel = new ProcessoAdmLogGeracaoPdfViewModel { ProcessoAdministrativoID = documento.ProcessoAdministrativoID, ComCapa = false, ComHistoricoProcesso = false };
                processoAdmLogGeracaoPdfViewModel = GerarMergeDocumentos(processoAdmLogGeracaoPdfViewModel, new List<ProcessoAdmDocumentoViewModel> { documento });
                if (!processoAdmLogGeracaoPdfViewModel.EhValido)
                {
                    EmiteMensagem(processoAdmLogGeracaoPdfViewModel.ObterMensagens());
                    return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/Documento/_ResultadoValidarDocumento.cshtml", viewModel);
                }

                AdicionarPDFNaSessao(File(processoAdmLogGeracaoPdfViewModel.NovoPdf, "application/pdf"));
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf!");
                EmiteMensagem(viewModel.ObterMensagens());
            }

            return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/Documento/_ResultadoValidarDocumento.cshtml", viewModel);
        }

        public ActionResult ProcessoTipoPublicacao()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var viewModel = new ConsultaPublicaTipoPublicacaoProcessoAdmViewModel
            {
                TiposPubclicacao = _tipoPublicacaoProcessoAdmApp.ObterAtivasQuePossuaVinculoComProcessoAtivo()
            };

            return View("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/TipoPublicacao/Index.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult ConsultaProcessoTipoPublicacao(ConsultaPublicaTipoPublicacaoProcessoAdmViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.EstadoValidoPesquisar();
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            _consultaPublicaTipoPublicacaoProcessoAdministrativoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/TipoPublicacao/_ResultadoPaginacao.cshtml", viewModel);
        }

        public ActionResult VisualizarPorTipoPublicacao(string numeroProtocolo)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var viewModel = _consultaPublicaProcessoAdministrativoApp.ObterPorNumeroProtocoloTipoPublicacao(numeroProtocolo);
            if (viewModel.EhValido) return View("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/TipoPublicacao/Visualizar.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("ProcessoTipoPublicacao");
        }

        public ActionResult ProcessoPublicoExterno()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/ProcessoPublicoExterno/Index.cshtml");
        }

        [HttpPost]
        public ActionResult ConsultaProcessoPublicoExterno(ConsultaPublicaProcessoPublicoExternoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            if (viewModel == null) return RedirectToAction("ProcessoPublicoExterno");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.EstadoValidoPesquisar();
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/ProcessoPublicoExterno/_ResultadoConsulta.cshtml", viewModel);

            viewModel = _consultaPublicaProcessoAdministrativoApp.ConsultaProcessoPublicoExterno(viewModel);
            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/ProcessoPublicoExterno/_ResultadoConsulta.cshtml", viewModel);
        }

        //public ActionResult ProcessoPublicoInterno()
        //{

        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    return View("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/ProcessoPublicoInterno/Index.cshtml");
        //}

        //[HttpPost]
        //public ActionResult ConsultaProcessoPublicoInterno(ConsultaPublicaProcessoPublicoInternoViewModel viewModel)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    if (viewModel == null) return RedirectToAction("ProcessoPublicoInterno");

        //    viewModel.ValorCaptchaSessao = ValorCaptcha;
        //    viewModel.EstadoValidoPesquisar();
        //    EmiteMensagem(viewModel.ObterMensagens());
        //    if (!viewModel.EhValido) return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/ProcessoPublicoInterno/_ResultadoConsulta.cshtml", viewModel);

        //    viewModel = _consultaPublicaProcessoAdministrativoApp.ConsultaProcessoPublicoInterno(viewModel);
        //    EmiteMensagem(viewModel.ObterMensagens());
        //    return PartialView("~/Views/Atendimento/ConsultaPublica/Processo/Administrativo/ProcessoPublicoInterno/_ResultadoConsulta.cshtml", viewModel);
        //}

        public PartialViewResult CarregarDocumentoProcessoAdmVisualizacao(Guid id)
        {
            return PartialView("~/Views/Processo/Administrativo/Visualizar/_AbaDocumentoCarregamento.cshtml", _anexoApp.ObterSumarioPorArquivoID(id));
        }

        public ActionResult GerarPdfProcessoAdministrativo(int processoAdministrativoID, string numeroProtocolo)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var processoAdmLogGeracaoPdfViewModel = GerarPdfProcessoAdministrativo(ENivelAcessoProcessoAdministrativo.Público________Externo, processoAdministrativoID, numeroProtocolo, null);
            AdicionarPDFNaSessao(File(processoAdmLogGeracaoPdfViewModel.NovoPdf, "application/pdf"));
            return PartialView("_ImprimirRelatorio");
        }

        public ActionResult GerarPdfProcessoAdministrativoPorInteressado(int processoAdministrativoID, string numeroProtocolo, string cpfCnpj)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var processoAdmLogGeracaoPdfViewModel = GerarPdfProcessoAdministrativo(ENivelAcessoProcessoAdministrativo.Público________Interno, processoAdministrativoID, numeroProtocolo, cpfCnpj);
            AdicionarPDFNaSessao(File(processoAdmLogGeracaoPdfViewModel.NovoPdf, "application/pdf"));
            return PartialView("_ImprimirRelatorio");
        }

        private ProcessoAdmLogGeracaoPdfViewModel GerarPdfProcessoAdministrativo(ENivelAcessoProcessoAdministrativo nivelAcessoProcessoAdministrativo, int processoAdministrativoID, string numeroProtocolo, string cpfCnpj)
        {
            var processoAdmLogGeracaoPdfViewModel = new ProcessoAdmLogGeracaoPdfViewModel { ProcessoAdministrativoID = processoAdministrativoID, ComHistoricoProcesso = true, ComCapa = true };
            try
            {
                var documentos = nivelAcessoProcessoAdministrativo == ENivelAcessoProcessoAdministrativo.Público________Externo ? _consultaPublicaDocumentoProcessoAdministrativoApp.ObterDocumentosProcessoPublicoExternoValidosParaMergePDF(numeroProtocolo)
                    : _consultaPublicaDocumentoProcessoAdministrativoApp.ObterDocumentosProcessoPublicoInternoValidosParaMergePDF(numeroProtocolo, cpfCnpj);

                if (!documentos.Any())
                {
                    processoAdmLogGeracaoPdfViewModel.EhValido = false;
                    processoAdmLogGeracaoPdfViewModel.NovoPdf = "O processo não possui documentos para a impressão!".TextoParaPdf();
                }
                else
                {
                    processoAdmLogGeracaoPdfViewModel = GerarMergeDocumentos(processoAdmLogGeracaoPdfViewModel, documentos);
                    if (!processoAdmLogGeracaoPdfViewModel.EhValido)
                        processoAdmLogGeracaoPdfViewModel.NovoPdf = processoAdmLogGeracaoPdfViewModel.ObterMensagensPorExtenso().TextoParaPdf();
                }
            }
            catch
            {
                processoAdmLogGeracaoPdfViewModel.EhValido = false;
                processoAdmLogGeracaoPdfViewModel.NovoPdf = "Não foi possível gerar o pdf!".TextoParaPdf();
            }

            return processoAdmLogGeracaoPdfViewModel;
        }
        private ProcessoAdmLogGeracaoPdfViewModel GerarMergeDocumentos(ProcessoAdmLogGeracaoPdfViewModel processoAdmLogGeracaoPdfViewModel, List<ProcessoAdmDocumentoViewModel> documentos)
        {
            processoAdmLogGeracaoPdfViewModel.DocumentosSelecionados = documentos.Select(x => x.ProcessoAdmDocumentoID).ToList();
            processoAdmLogGeracaoPdfViewModel = ProcessoAdministrativoHelper.GerarCapaAssinaturasCienciasDocumentosTexto(processoAdmLogGeracaoPdfViewModel, _processoAdmLogGeracaoPdfApp, new UsuarioLogado { Nome = "Sistema" });
            if (!processoAdmLogGeracaoPdfViewModel.EhValido) return processoAdmLogGeracaoPdfViewModel;

            processoAdmLogGeracaoPdfViewModel = _consultaPublicaDocumentoProcessoAdministrativoApp.GerarMergeDocumentos(processoAdmLogGeracaoPdfViewModel, documentos, UrlConsultaDocumento);
            return processoAdmLogGeracaoPdfViewModel;
        }
    }
}