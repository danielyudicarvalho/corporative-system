namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAIJulgamentoRelator ObterParaRelatar(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAIJulgamentoRelator = new ProcessoAIJulgamentoRelator();

            var processoAutoInfracao = ObterParaRelatar(usuarioLogado, processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido)
            {
                processoAIJulgamentoRelator.AdicionarQuebrasDeRegra(processoAutoInfracao.ObterMensagens());
                return processoAIJulgamentoRelator;
            }

            processoAIJulgamentoRelator = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator;
            return processoAIJulgamentoRelator;
        }

        public ProcessoAutoInfracao Relatar(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator relatoTela, UsuarioLogado usuarioLogado)
        {
            return Relatar(processoAutoInfracaoID, false, relatoTela, usuarioLogado);
        }

        public ProcessoAutoInfracao RelatarEnviandoParaJulgamento(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator relatoTela, UsuarioLogado usuarioLogado)
        {
            return Relatar(processoAutoInfracaoID, true, relatoTela, usuarioLogado);
        }

        public ProcessoAutoInfracao AlterarSituacaoRelato(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator relatoTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            relatoTela.MotivoAlterarSituacao = relatoTela.ProcessoMotivoAlterarSituacaoID.HasValue ? _processoMotivoRepository.ObterPorID(relatoTela.ProcessoMotivoAlterarSituacaoID.Value) : null;

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao.AlterarSituacaoRelato(relatoTela, usuarioLogado.UsuarioID);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                if (relatoTela.SituacaoValorID == ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA)
                {
                    processoAutoInfracao = TramitarProcessoAdministrativoAposDiligenciarRelatoOuInstrucao(processoAutoInfracao, usuarioLogado);
                    if (!processoAutoInfracao.EhValido) return processoAutoInfracao;
                }

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagemDeSucesso("Situação do relato alterada com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível alterar a situação do relato!");

            return processoAutoInfracao;
        }

        private ProcessoAutoInfracao Relatar(int processoAutoInfracaoID, bool enviandoParaJulgamento, ProcessoAIJulgamentoRelator relatoTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            relatoTela.MotivoPenalidade = relatoTela.ProcessoMotivoID.HasValue ? _processoMotivoRepository.ObterPorID(relatoTela.ProcessoMotivoID.Value) : null;
            processoAutoInfracao.Relatar(relatoTela, enviandoParaJulgamento, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                if (enviandoParaJulgamento)
                {
                    processoAutoInfracao = SalvarDocumentoRelatoNoProcessoAdm(processoAutoInfracao, usuarioLogado);
                    if (processoAutoInfracao.EhValido && relatoTela.SituacaoValorID == ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA)
                        processoAutoInfracao = TramitarProcessoAdministrativoAposDiligenciarRelatoOuInstrucao(processoAutoInfracao, usuarioLogado);
                }

                if (processoAutoInfracao.EhValido && _repository.Atualizar(processoAutoInfracao))
                {
                    processoAutoInfracao.AdicionarMensagemDeSucesso($"Relato salvo {(enviandoParaJulgamento ? "e enviado para julgamento " : string.Empty)} com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra($"Não foi possível salvar {(enviandoParaJulgamento ? "e enviar o relato para julgamento" : "o relato")}!");
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao SalvarDocumentoRelatoNoProcessoAdm(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            var tituloDoc = $"Relato - {(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID.HasValue ? $"Justificativa - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID.Descricao()} - " : string.Empty)}{processoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao()} - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}";
            var texto = !processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID.HasValue ? $"<p><b>Relatório Fundamentado:</b></p>{processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Fundamentacao} <br> <p><b>Voto:</b></p>{processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Voto}" : processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Justificativa;

            if (!processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ProcessoAdmDocumentoID.HasValue || processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.EXCLUÍDO)
            {
                var documento = new ProcessoAdmDocumento
                {
                    ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID,
                    Titulo = tituloDoc,
                    Texto = texto
                };

                documento = _documentoProcessoAdmService.NovoDocumento(documento, usuarioLogado);
                if (!documento.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                    return processoAutoInfracao;
                }

                processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento = documento;
                processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ProcessoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
            }
            else
            {
                if (processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO)
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("O relato não pode ser salvo pois o documento do relato foi finalizado no Processo Administrativo!");
                    return processoAutoInfracao;
                }

                processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.Titulo = tituloDoc;
                processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.Texto = texto;
                processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento = _documentoProcessoAdmService.AlterarDocumento(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento, usuarioLogado);
                if (!processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.ObterMensagens());
                    return processoAutoInfracao;
                }
            }

            processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento = _documentoProcessoAdmService.Finalizar(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento, usuarioLogado);
            if (processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Documento.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ObterParaRelatar(UsuarioLogado usuarioLogado, int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeRelatar(usuarioLogado);
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao TramitarProcessoAdministrativoAposDiligenciarRelatoOuInstrucao(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            var processoTramite = new ProcessoAdmTramitar
            {
                AreaDestinoID = (int)EArea.ÁREA_DE_CONTROLE_E_INSTRUÇÃO_DE_PROCESSOS,
                ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID,
                UsuarioID = usuarioLogado.UsuarioID
            };
            processoAutoInfracao.ProcessoAdministrativo = _tramitarProcessoAdmService.Tramitar(processoTramite, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
    }
}