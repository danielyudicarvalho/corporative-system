namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Novo;
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("GerarProcessoAutoInfracao", _controller)]
        public ActionResult GerarProcessoAutoInfracao()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Novo/ProcessosAutoInfracao.cshtml", _autoInfracaoApplication.ObterAutosParaGerarProcesso());
        }

        [PermissaoAcesso("GerarProcessoAutoInfracao", _controller)]
        public ActionResult GerarProcessoAI(int autoInfracaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _autoInfracaoApplication.ObterParaGerarProcesso(autoInfracaoID);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("GerarProcessoAutoInfracao");
            }

            viewModel.ConfigurarParaGerarProcessoAutoInfracao(null);
            return View("~/Views/Processo/AutoInfracao/Novo/GerarProcessoAutoInfracao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarProcessoAutoInfracao", _controller)]
        public ActionResult GerarProcessoAI(GerarProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = ObterFichaVisitaComAnexosERecursosSelecionados(viewModel);
            GerarRelatorioComAnexoInstrucaoAutoInfracao(ref viewModel);
            GerarRelatorioBoletoQuite(ref viewModel);

            if (viewModel.EhValido)
            {
                viewModel = _processoAutoInfracaoApp.GerarProcessoAutoInfracao(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
                if (viewModel.EhValido)
                {
                    EmiteMensagem(viewModel.ObterMensagens());
                    return RedirectToAction("GerarProcessoAutoInfracao");
                }
            }

            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.ConfigurarParaGerarProcessoAutoInfracao(_autoInfracaoApplication.ObterParaGerarProcesso(viewModel.AutoInfracaoID));
            return View("~/Views/Processo/AutoInfracao/Novo/GerarProcessoAutoInfracao.cshtml", viewModel);
        }

        private GerarProcessoAutoInfracaoViewModel ObterFichaVisitaComAnexosERecursosSelecionados(GerarProcessoAutoInfracaoViewModel viewModel)
        {
            try
            {
                if (!_fichaVisitaApp.ExisteRelatorioPorResponsavel(viewModel.FichaVisitaID, viewModel.CpfCnpjAutuado))
                {
                    viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório da Ficha de Visita!");
                    return viewModel;
                }

                var viewModelFicha = _fichaVisitaApp.ObterParaVisualizar(viewModel.FichaVisitaID);
                var arquivoID = viewModelFicha.ObterArquivoIDPdfAssinadoPorCpfCnpjDoResponsavel(viewModel.CpfCnpjAutuado);

                if (arquivoID.HasValue)
                {
                    viewModel.RelatorioFichaVisita = new DocumentoPdf
                    {
                        Arquivo = _anexoApp.ObterPorArquivoID(arquivoID.Value)?.Arquivo,
                        Data = Now,
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                    };
                }
                else
                {
                    var relatorioFicha = new EmitirRelatorio(_fichaVisitaApp.EmitirRelatorioPorResponsavel(viewModel.FichaVisitaID, viewModel.CpfCnpjAutuado)).ObtemRelatorioBinario();
                    var relatorioComAnexos = _fichaVisitaApp.EmitirRelatorioComAnexos(relatorioFicha, viewModel.FichaVisitaID);

                    if (relatorioComAnexos.RelatorioFichaComAnexos.Arquivo == null)
                    {
                        viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório da Ficha de Visita!");
                        return viewModel;
                    }

                    viewModel.RelatorioFichaVisita = relatorioComAnexos.RelatorioFichaComAnexos;
                }
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório da Ficha de Visita!");
            }

            try
            {
                foreach (var defesaRecursoID in viewModel.DefesasSelecionadas)
                {
                    _defesaRecursoApp.EntidadeRelatorio = new Relatorio { ID = defesaRecursoID };
                    if (!_defesaRecursoApp.ExisteRelatorio())
                    {
                        viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso!");
                        break;
                    }

                    var documentoDefesaRecurso = new DocumentoPdf
                    {
                        DocumentoID = defesaRecursoID,
                        Arquivo = new EmitirRelatorio(_defesaRecursoApp.EmitirRelatorio()).ObtemRelatorioBinario(),
                        Data = Now,
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                    };
                    _defesaRecursoApp.ObterArts(defesaRecursoID).ForEach(art =>
                    {
                        documentoDefesaRecurso.Complementares.Add(new DocumentoPdf
                        {
                            NomeDocumento = $"ART {art.Numero}",
                            Arquivo = new EmitirRelatorio(_artApp.EmitirRelatorioArt(art.ArtID, WebConfig.EnderecoDaAplicacao)).ObtemRelatorioBinario(),
                            Data = Now,
                            TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                        });
                    });
                    viewModel.RelatoriosRecursos.Add(documentoDefesaRecurso);
                }
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso!");
            }

            return viewModel;
        }
        private void GerarRelatorioBoletoQuite(ref GerarProcessoAutoInfracaoViewModel viewModel)
        {
            try
            {
                if (string.IsNullOrEmpty(viewModel.NossoNumero)) return;

                viewModel.RelatorioBoletoQuite = new DocumentoPdf
                {
                    Arquivo = new EmitirRelatorio(_boletoApp.EmitirRelatorioReciboBoletoQuite(viewModel.NossoNumero)).ObtemRelatorioBinario(),
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                };
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do boleto quite!");
            }
        }
        private void GerarRelatorioComAnexoInstrucaoAutoInfracao(ref GerarProcessoAutoInfracaoViewModel viewModel)
        {
            var autoViewModel = _autoInfracaoApplication.ObterPorID(viewModel.AutoInfracaoID);

            if (autoViewModel == null || autoViewModel.Instrucoes.All(x => x.SituacaoValorID != ESituacaoInstrucaoAI.ATIVO)) return;

            foreach (var instrucaoViewModel in autoViewModel.Instrucoes.Where(x => x.SituacaoValorID == ESituacaoInstrucaoAI.ATIVO))
            {
                var anexos = new List<DocumentoPdf>
                {
                    new DocumentoPdf
                    {
                        Arquivo = new EmitirRelatorio(_autoInfracaoApplication.EmitirRelatorioInstrucaoAutoInfracao(instrucaoViewModel.AutoInfracaoInstrucaoID)).ObtemRelatorioBinario(),
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                        Data = Now
                    }
                };

                foreach (var sumarioAnexoViewModel in instrucaoViewModel.Anexos)
                {
                    var anexo = _anexoApp.ObterPorArquivoID(sumarioAnexoViewModel.ArquivoID);

                    if (anexo == null) continue;

                    anexos.Add(new DocumentoPdf
                    {
                        Arquivo = anexo.Arquivo,
                        TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)anexo.ObterTipoExtensaoDocumento(),
                        Data = Now
                    });
                }

                viewModel.RelatoriosInstrucoes.Add(new DocumentoPdf { Arquivo = PdfHelper.MergePdfs(anexos), TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF, Data = Now, DocumentoID = instrucaoViewModel.AutoInfracaoInstrucaoID });
            }
        }
    }
}