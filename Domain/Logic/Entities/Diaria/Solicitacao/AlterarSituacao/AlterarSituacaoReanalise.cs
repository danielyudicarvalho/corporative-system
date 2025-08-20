namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;

    public partial class DiariaSolicitacao
    {
        private void AlterarSituacaoParaReanalise(DiariaMotivo motivo, string justificativaRejeicaoCorrecao, int usuarioID)
        {
            JustificativaRejeicaoCorrecao = justificativaRejeicaoCorrecao;
            DiariaMotivoID = motivo?.DiariaMotivoID;
            Motivo = motivo;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.REANÁLISE, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
            if (!EhValido) return;

            EstadoValidoAlterarSituacaoParaReanalise();
        }
        private void EstadoValidoAlterarSituacaoParaReanalise()
        {
            EstadoValidoAlterarSituacao();
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(JustificativaRejeicaoCorrecao))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (!DiariaMotivoID.HasValue || Motivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else
            {
                Motivo.VerificaSeEstaComSituacao(ESituacaoDiariaMotivo.ATIVO);
                if (!Motivo.EhValido) AdicionarQuebrasDeRegra(Motivo.ObterMensagens());
            }
        }
        private ESituacaoDiariaSolicitacao[] ObterSituacoesQuePermitemAlterarSituacaoParaReanalise()
        {
            return new[]
            {
                ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
                ESituacaoDiariaSolicitacao.FINALIZADA
            };
        }
    }
}