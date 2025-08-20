namespace MVC.Helpers.ProcessoAdministrativo
{
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Architecture;
    using System;
    using Commons.Log;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Logic.Entities.Autenticacao;
    using static System.DateTime;

    public static class ProcessoAdministrativoHelper
    {
        public static ProcessoAdmLogGeracaoPdfViewModel GerarCapaAssinaturasCienciasDocumentosTexto(ProcessoAdmLogGeracaoPdfViewModel log, IProcessoAdmLogGeracaoPdfApplication processoAdmLogGeracaoPdfApp, UsuarioLogado usuarioLogado)
        {
            try
            {
                log.DocumentosSelecionados.ForEach(processoAdmDocumentoID =>
                {
                    DocumentoPdf documentoPdfAssinaturasValidasOuCienciasValidas = null;
                    if (processoAdmLogGeracaoPdfApp.ProcessoAdmDocumentoPossuiAssinaturasValidasOuCienciasValidas(processoAdmDocumentoID))
                    {
                        documentoPdfAssinaturasValidasOuCienciasValidas = new DocumentoPdf
                        {
                            DocumentoID = processoAdmDocumentoID,
                            Arquivo = new EmitirRelatorio(processoAdmLogGeracaoPdfApp.EmitirRelatorioAssinaturasCienciasDocumento(processoAdmDocumentoID)).ObtemRelatorioBinario(),
                            Data = Now,
                            TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                        };
                    }

                    if (processoAdmLogGeracaoPdfApp.ProcessoAdmDocumentoEhTexto(processoAdmDocumentoID))
                    {
                        var processoAdmDocumentoTexto = new DocumentoPdf
                        {
                            DocumentoID = processoAdmDocumentoID,
                            Arquivo = new EmitirRelatorio(processoAdmLogGeracaoPdfApp.EmitirRelatorioProcessoAdmDocumentoTexto(processoAdmDocumentoID)).ObtemRelatorioBinario(),
                            Data = Now,
                            TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                        };

                        if (documentoPdfAssinaturasValidasOuCienciasValidas != null)
                            processoAdmDocumentoTexto.Complementares.Add(documentoPdfAssinaturasValidasOuCienciasValidas);

                        log.DocumentosPDF.Add(processoAdmDocumentoTexto);
                    }
                    else if (documentoPdfAssinaturasValidasOuCienciasValidas != null)
                        log.DocumentosPDF.Add(documentoPdfAssinaturasValidasOuCienciasValidas);
                });

                if (log.ComHistoricoProcesso)
                {
                    var arquivoHistorico = new EmitirRelatorio(processoAdmLogGeracaoPdfApp.EmitirRelatorioHistoricoProcesso(log.ProcessoAdministrativoID)).ObtemRelatorioBinario();
                    if (arquivoHistorico == null)
                    {
                        log.AdicionarQuebraDeRegra("Não foi possível gerar o histórico para a capa do processo!");
                        return log;
                    }

                    //Adicionado uma hora a mais para a ordenação do objetos com o campo EhCapa = true
                    log.DocumentosPDF.Add(new DocumentoPdf
                    {
                        Arquivo = arquivoHistorico,
                        Data = Now.AddHours(1),
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                        EhCapa = true
                    });
                }

                if (log.ComCapa)
                {
                    var arquivoCapa = new EmitirRelatorio(processoAdmLogGeracaoPdfApp.EmitirRelatorioCapaProcesso(log.DocumentosSelecionados, usuarioLogado)).ObtemRelatorioBinario();
                    if (arquivoCapa == null)
                    {
                        log.AdicionarQuebraDeRegra("Não foi possível gerar a capa do processo!");
                        return log;
                    }

                    log.DocumentosPDF.Add(new DocumentoPdf
                    {
                        Arquivo = arquivoCapa,
                        Data = Now,
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                        EhCapa = true
                    });
                }
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                log.AdicionarQuebraDeRegra("Não foi possível gerar o pdf!");
            }

            return log;
        }
    }
}