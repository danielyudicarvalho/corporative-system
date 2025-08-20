namespace Domain.Logic.Entities.Reuniao.Pauta
{
    using ConstantTypes;
    using System.Linq;

    public partial class ReuniaoPauta
    {
        public bool PodeGerarConvocacao()
        {
            return SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && (ReuniaoValida == null || ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && Convocacoes.All(c => c.SituacaoValorID != ESituacaoReuniaoConvocacao.ATIVA);
        }

        internal void VerificaSePodeGerarConvocacao()
        {
            if (PodeGerarConvocacao()) return;

            if (SituacaoValorID != ESituacaoReuniaoPauta.ATIVA)
            {
                AdicionarQuebraDeRegra("Não é permitido gerar convocação para está pauta, a mesma não está ativa!");
                return;
            }

            AdicionarQuebraDeRegra("Não é permitido gerar convocação para está pauta, a mesma já possui convocação gerada!");
        }

        public bool PodeAdicionarConvocado()
        {
            return SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && (ReuniaoValida == null || ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && ConvocacaoValida?.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA;
        }
    }
}