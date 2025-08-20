namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao ObterParaInstruir(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeInstruir(usuarioLogado);
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao InstruirEnviandoParaRelato(int processoAutoInfracaoID, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, UsuarioLogado usuarioLogado)
        {
            return InstruirRelato(processoAutoInfracaoID, true, instrucaoTecnicaTela, usuarioLogado);
        }

        public ProcessoAutoInfracao InstruirRelato(int processoAutoInfracaoID, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, UsuarioLogado usuarioLogado)
        {
            return InstruirRelato(processoAutoInfracaoID, false, instrucaoTecnicaTela, usuarioLogado);
        }

        private ProcessoAutoInfracao InstruirRelato(int processoAutoInfracaoID, bool enviandoParaRelato, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            instrucaoTecnicaTela.MotivoPenalidade = instrucaoTecnicaTela.MotivoPenalidadeID.HasValue ? _processoMotivoRepository.ObterPorID(instrucaoTecnicaTela.MotivoPenalidadeID.Value) : null;
            processoAutoInfracao.Instruir(enviandoParaRelato, instrucaoTecnicaTela, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                if (enviandoParaRelato)
                {
                    processoAutoInfracao = SalvarDocumentoInstrucaoTecnicaNoProcessoAdm(processoAutoInfracao, usuarioLogado);
                    if (processoAutoInfracao.EhValido)
                    {
                        switch (processoAutoInfracao.SituacaoValorID)
                        {
                            case ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA:
                                processoAutoInfracao = TramitarProcessoAdministrativoAposDiligenciarRelatoOuInstrucao(processoAutoInfracao, usuarioLogado);
                                break;
                            case ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO:
                                var controleAssinatura = new ProcessoAdmControleAssinatura
                                {
                                    ProcessoAdmDocumentoID = processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.ProcessoAdmDocumentoID ?? 0,
                                    TipoAssinaturaValorID = ProcessoAIJulgamentoInstrucaoTecnica.TipoAssinatura
                                };

                                var processoAdm = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(processoAutoInfracao.ProcessoAdministrativoID, new List<int> { usuarioLogado.UsuarioID }, controleAssinatura, usuarioLogado);
                                if (!processoAdm.EhValido) processoAutoInfracao.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                                break;
                        }
                    }
                }

                if (processoAutoInfracao.EhValido && _repository.Atualizar(processoAutoInfracao))
                {
                    processoAutoInfracao.AdicionarMensagemDeSucesso("Instrução técnica realizada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível realizar a instrução técnica!");
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao SalvarDocumentoInstrucaoTecnicaNoProcessoAdm(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            var situacaoPenalidadeEhDeclararSeImpedidoOuDiligencia = new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoPenalidadeValorID ?? 0);
            var tituloDoc = $"Instrução Técnica - {(situacaoPenalidadeEhDeclararSeImpedidoOuDiligencia ? $"Justificativa - {processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoPenalidadeValorID.Descricao()} - " : string.Empty)}{processoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao()} - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}";
            var texto = !situacaoPenalidadeEhDeclararSeImpedidoOuDiligencia ? $"<p><b>Fundamentação Técnica:</b></p>{processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Fundamentacao} <br> <p><b>Conclusão e Sugestão de Voto:</b></p>{processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SugestaoVoto}<br/><br/><br/><br/><br/><br/><br/><p style=\"text-align:center\"><em>Assinado digitalmente</em><br/><strong>{usuarioLogado.Nome}</strong></p>" : processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade;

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

            documento = _documentoProcessoAdmService.Finalizar(documento, usuarioLogado);
            if (documento.EhValido)
            {
                processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento = documento;
                processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.ProcessoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
                return processoAutoInfracao;
            }

            processoAutoInfracao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
            return processoAutoInfracao;
        }
    }
}