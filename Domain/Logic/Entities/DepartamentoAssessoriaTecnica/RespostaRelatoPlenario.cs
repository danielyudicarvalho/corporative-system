namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using System;

    public class RespostaRelatoPlenario : BaseEntity
    {
        public int RespostaRelatoPlenarioID { get; set; }
        public ESituacaoRelatoPlenario SituacaoValorID { get; set; }
        public string Motivo { get; set; }

        public string ObterParaEnviarEmailOuNotificacao()
        {
            switch (SituacaoValorID)
            {
                case ESituacaoRelatoPlenario.DEFERIDO:
                    return "Teve a sua resposta deferida pelo plenário";
                case ESituacaoRelatoPlenario.INDEFERIDO:
                    return "Teve a sua resposta indeferida pelo plenário";
                default:
                    throw new ArgumentOutOfRangeException(nameof(SituacaoValorID), SituacaoValorID, null);
            }
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
            else if (SituacaoValorID == ESituacaoRelatoPlenario.INDEFERIDO && string.IsNullOrEmpty(Motivo))
                AdicionarQuebraDeRegra($"Para a situação {SituacaoValorID.Descricao()}, informe o motivo!");

            return EhValido;
        }
    }
}