namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public bool PodeAlterarSituacao()
        {
            return ObterSituacoesQuePermitemAlterarSituacaoDaDiaria().Contains(SituacaoValorID) || ObterSituacoesQuePermitemAlterarSituacaoParaReanalise().Contains(SituacaoValorID);
        }

        public void AlterarSituacao(DiariaSolicitacao solicitacaoTela, int usuarioID)
        {
            VerificaSePodeAlterarSituacao(solicitacaoTela.SituacaoValorID);
            if (!EhValido) return;

            switch (solicitacaoTela.SituacaoValorID)
            {
                case ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO:
                case ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA:
                case ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO:
                case ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO:
                case ESituacaoDiariaSolicitacao.AUTORIZADA:
                    AtualizarSituacaoGerandoHistorico(solicitacaoTela.SituacaoValorID, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
                    if (!EhValido) return;

                    EstadoValidoAlterarSituacao();
                    break;
                case ESituacaoDiariaSolicitacao.REANÁLISE:
                    AlterarSituacaoParaReanalise(solicitacaoTela.Motivo, solicitacaoTela.JustificativaRejeicaoCorrecao, usuarioID);
                    break;
                default:
                    AdicionarQuebraDeRegra($"Não é permitido alterar a situação da solicitação de diária para {solicitacaoTela.SituacaoValorID.Descricao()}!");
                    break;
            }
        }

        public bool PodeCancelarSolictacaoDiaria()
        {
            return (ProcessoAdministrativo == null || ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO)
                && !new[] { ESituacaoDiariaSolicitacao.CANCELADA, ESituacaoDiariaSolicitacao.FINALIZADA }.Contains(SituacaoValorID);
        }

        public void Cancelar(string justificativa, int usuarioID)
        {
            if (ProcessoAdministrativo != null)
            {
                ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
                if (!ProcessoAdministrativo.EhValido)
                {
                    AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                    return;
                }
            }

            if (new[] { ESituacaoDiariaSolicitacao.CANCELADA, ESituacaoDiariaSolicitacao.FINALIZADA }.Contains(SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"Não é permitido cancelar a solicitação de diária porque a mesma está {SituacaoValorID.Descricao()}!");
                return;
            }

            if (string.IsNullOrWhiteSpace(justificativa))
            {
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
                return;
            }

            JustificativaRejeicaoCorrecao = justificativa;
            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.CANCELADA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }

        private void VerificaSePodeAlterarSituacao(ESituacaoDiariaSolicitacao situacaoValorID)
        {
            if (situacaoValorID == ESituacaoDiariaSolicitacao.REANÁLISE && !ObterSituacoesQuePermitemAlterarSituacaoParaReanalise().Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Para alterar a situação para {situacaoValorID.Descricao()} a situação atual deve ser {string.Join(" ou ", ObterSituacoesQuePermitemAlterarSituacaoParaReanalise().Select(x => x.Descricao()))}!");
            else if (situacaoValorID != ESituacaoDiariaSolicitacao.REANÁLISE)
            {
                var situacaoDiariaComCotacao = ObterSituacoesQuePermitemAlterarSituacaoDaDiaria().Union(new List<ESituacaoDiariaSolicitacao> { ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO }).ToArray();
                if (!situacaoDiariaComCotacao.Contains(SituacaoValorID))
                    AdicionarQuebraDeRegra($"Para alterar a situação para {situacaoValorID.Descricao()} a situação atual deve ser {string.Join(" ou ", situacaoDiariaComCotacao.Select(x => x.Descricao()))}!");
            }

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void EstadoValidoAlterarSituacao()
        {
            VerificaSeEstaComSituacao(new[]
            {
                ESituacaoDiariaSolicitacao.REANÁLISE,
                ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO,
                ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA,
                ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO,
                ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,
                ESituacaoDiariaSolicitacao.AUTORIZADA
            });
        }
        private ESituacaoDiariaSolicitacao[] ObterSituacoesQuePermitemAlterarSituacaoDaDiaria()
        {
            return new[]
            {
                ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO,
                ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA,
                ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO,
                ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,
                ESituacaoDiariaSolicitacao.AUTORIZADA
            };
        }
    }
}