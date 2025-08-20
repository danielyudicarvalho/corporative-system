namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.Administrativo;
    using ConstantTypes.Processo.AutoInfracao;
    using System.Linq;
    using static System.DateTime;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeAtualizarSituacao()
        {
            return ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && new[]
            {
                ESituacaoProcessoAutoInfracao.GERADO,
                ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
                ESituacaoProcessoAutoInfracao.REANÁLISE,
                ESituacaoProcessoAutoInfracao.JULGADO,
                ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
                ESituacaoProcessoAutoInfracao.ARQUIVADO,
                ESituacaoProcessoAutoInfracao.PRESCRITO,
                ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
                ESituacaoProcessoAutoInfracao.EM_PAGAMENTO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA,
                ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA
            }.Contains(SituacaoValorID);
        }

        internal void VerificaSePodeAtualizarSituacao(ESituacaoProcessoAutoInfracao situacaoValorID)
        {
            VerificaSeSituacaoAtualPermiteAtualizarSituacao();
            if (!EhValido) return;

            EstadoValidoAtualizarSituacao(situacaoValorID);
        }

        private void VerificaSeSituacaoAtualPermiteAtualizarSituacao()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            var situacoes = new[]
            {
                ESituacaoProcessoAutoInfracao.GERADO,
                ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
                ESituacaoProcessoAutoInfracao.REANÁLISE,
                ESituacaoProcessoAutoInfracao.JULGADO,
                ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
                ESituacaoProcessoAutoInfracao.ARQUIVADO,
                ESituacaoProcessoAutoInfracao.PRESCRITO,
                ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
                ESituacaoProcessoAutoInfracao.EM_PAGAMENTO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA,
                ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
                ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA
            };
            if (!situacoes.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo quando o mesmo estiver com a situação {string.Join(",", situacoes.Select(x => x.Descricao().ToLower()))}!");
        }
        private void EstadoValidoAtualizarSituacao(ESituacaoProcessoAutoInfracao situacaoValorID)
        {
            if (situacaoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Informe a nova situação do processo!");
                return;
            }

            var situacoesPermitidas = new[]
            {
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.ARQUIVADO,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.PRESCRITO,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.REANÁLISE,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.NULIDADE,
                (ESituacaoProcessoAutoInfracao)EAtualizarSituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA,
                ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA
            };
            if (!situacoesPermitidas.Contains(situacaoValorID))
            {
                AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {string.Join(",", situacoesPermitidas.Select(x => x.Descricao().ToLower()))}!");
                return;
            }

            if (situacaoValorID == ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO)
            {
                if (!new[] { ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA, ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO }.Contains(SituacaoValorID))
                {
                    AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {situacaoValorID.Descricao().ToLower()} quando o mesmo estiver com a situação {ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA.Descricao().ToLower()}, {ESituacaoProcessoAutoInfracao.JULGADO.Descricao().ToLower()} ou {ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO.Descricao().ToLower()}!");
                    return;
                }

                if (ProcessoAIJulgamentoValido == null || ProcessoAIJulgamentoValido.NivelInstanciaValorID == ENivelInstanciaProcesso.Terceira_Instância)
                {
                    AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {situacaoValorID.Descricao().ToLower()} até a {ENivelInstanciaProcesso.Segunda_Instância.Descricao().ToLower()}!");
                    return;
                }

                if (ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.HasValue && !new[] { ESituacaoPenalidade.Manter_em_grau_mínimo, ESituacaoPenalidade.Grau_máximo }.Contains(ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.Value))
                {
                    AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {situacaoValorID.Descricao().ToLower()} quando a situação da penalidade for ({ESituacaoPenalidade.Manter_em_grau_mínimo.Descricao().ToLower()} ou {ESituacaoPenalidade.Grau_máximo.Descricao().ToLower()})!");
                    return;
                }
            }

            if (SituacaoValorID != ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA && situacaoValorID == ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA)
            {
                AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA.Descricao().ToLower()} quando o mesmo estiver com a situação {ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA.Descricao().ToLower()}!");
                return;
            }

            var situacoesNecessitamDeJulgamento = new[] { ESituacaoProcessoAutoInfracao.REANÁLISE, ESituacaoProcessoAutoInfracao.NULIDADE };
            if (situacoesNecessitamDeJulgamento.Contains(situacaoValorID))
            {
                if (!JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any())
                {
                    AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {string.Join(",", situacoesNecessitamDeJulgamento.Select(x => x.Descricao().ToLower()))} quando o mesmo tiver julgamento informado!");
                    return;
                }

                if (situacaoValorID == ESituacaoProcessoAutoInfracao.NULIDADE && ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID != ESituacaoPenalidade.Nulidade)
                {
                    AdicionarQuebraDeRegra($"Só é permitido atualizar a situação do processo para {ESituacaoProcessoAutoInfracao.NULIDADE.Descricao()} quando a penalidade do julgamento for {ESituacaoPenalidade.Nulidade.Descricao().ToLower()}!");
                    return;
                }
            }

            var situacoesInformarMotivoJustificativa = new[] { ESituacaoProcessoAutoInfracao.ARQUIVADO, ESituacaoProcessoAutoInfracao.REANÁLISE, ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA, ESituacaoProcessoAutoInfracao.NULIDADE };
            if (situacoesInformarMotivoJustificativa.Contains(situacaoValorID))
            {
                if (string.IsNullOrWhiteSpace(Justificativa))
                {
                    AdicionarQuebraDeRegra($"Quando a nova situação do processo for {string.Join(",", situacoesInformarMotivoJustificativa.Select(x => x.Descricao().ToLower()))} a justificativa deve ser informada!");
                    return;
                }

                if (ProcessoMotivo == null)
                {
                    AdicionarQuebraDeRegra($"Quando a nova situação do processo for {string.Join(", ", situacoesInformarMotivoJustificativa.Select(x => x.Descricao().ToLower()))} o motivo deve ser informado!");
                    return;
                }

                ProcessoMotivo.VerificaSeEstaAtivoESituacaoProcessoAutoInfracaoEhValida(situacaoValorID);
                if (!ProcessoMotivo.EhValido)
                {
                    AdicionarQuebrasDeRegra(ProcessoMotivo.ObterMensagens());
                    return;
                }
            }

            if (situacaoValorID == ESituacaoProcessoAutoInfracao.PRESCRITO)
            {
                if (ProcessoAdministrativo.NaturezaProcesso == ENaturezaProcessoAdministrativo.Físico) return;

                var dataUltimaInteracao = ProcessoAdministrativo.Historicos.Last().DataAcao;
                if (Today < dataUltimaInteracao.AddYears(3))
                    AdicionarQuebraDeRegra("Só é permitido atualizar a situação do processo para prescrito quando a natureza do processo for físico ou a última interação no processo seja igual ou superior a três anos consecutivos!");
            }

            if (situacaoValorID != ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA) return;
            VerificaSeExisteUltimoJulgamentoAtivo();
            if (!EhValido) return;

            //Já passou pela dívida ativa antes, não precisa validar prazo ou valor
            if (DividasAtiva.Any()) return;

            VerificaSeUltimoJulgamentoAtivoPossuiTituloFinanceiroGeradoSemPagamentoOuTermoConfissaoValidoComPagamentoEComParcelasEmAberto();
            ProcessoAIJulgamentoValido.VerificaSePossuiDataRecebimentoAROuDataPublicacaoDiarioOficial();
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }
        private void VerificaSeUltimoJulgamentoAtivoPossuiTituloFinanceiroGeradoSemPagamentoOuTermoConfissaoValidoComPagamentoEComParcelasEmAberto()
        {
            var titulo = ProcessoAIJulgamentoValido?.Titulo;
            var termoConfissao = ObterUltimaConfissaoDeDividaAtivaValidaComPagamentoEComParcelasEmAberto();

            if (termoConfissao == null && titulo == null)
            {
                AdicionarQuebraDeRegra($"O Processo de auto de infração {ProcessoAdministrativo?.NumeroProtocoloFormatado} não possui título financeiro gerado para o julgamento ativo ou termo de confissão válido!");
                return;
            }

            if (titulo == null) return;

            if (titulo.SituacaoValorID != ESituacaoTitulo.ATIVO)
                AdicionarQuebraDeRegra($"O Processo de auto de infração {ProcessoAdministrativo?.NumeroProtocoloFormatado} não possui título financeiro ATIVO para o último julgamento ativo!");

            if (titulo.PossuiPagamentoComBaixaAutomatica())
                AdicionarQuebraDeRegra($"O Processo de auto de infração {ProcessoAdministrativo?.NumeroProtocoloFormatado} possui título financeiro com pagamento para o julgamento ativo!");
        }
    }
}