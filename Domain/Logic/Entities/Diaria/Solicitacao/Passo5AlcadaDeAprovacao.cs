namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;

    public partial class DiariaSolicitacao
    {
        public void InformarAlcadaDeAprovacao(DiariaSolicitacao solicitacao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação, solicitacao, usuarioID);
            if (!EhValido) return;

            DiariaAlcadaAprovacaoID = solicitacao.DiariaAlcadaAprovacaoID;
            AlcadaAprovacao = solicitacao.AlcadaAprovacao;

            EstadoValidoAlcadaAprovacao();
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação, usuarioID);
        }

        internal bool EstadoValidoAlcadaAprovacao()
        {
            if (DiariaAlcadaAprovacaoID == null || DiariaAlcadaAprovacaoID <= 0 || AlcadaAprovacao == null)
            {
                AdicionarQuebraDeRegra("Informe a Alçada de Aprovação!");
                return EhValido;
            }

            if (TipoParticipacaoValorID != AlcadaAprovacao.TipoParticipacaoValorID)
                AdicionarQuebraDeRegra($"A alçada informada não é para o tipo de participação {TipoParticipacaoValorID.Descricao()}!");

            AlcadaAprovacao.VerificaSeEstaComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA);
            if (AlcadaAprovacao.EhValido) return EhValido;

            AdicionarMensagens(AlcadaAprovacao.ObterMensagens());
            EhValido = false;
            return EhValido;
        }
    }
}