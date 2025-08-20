namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    public class RespostaRelatoCamara : BaseEntity
    {
        public int RespostaRelatoCamaraID { get; set; }
        public ESituacaoRelatoCamara SituacaoValorID { get; set; }
        public string Motivo { get; set; }
        public int? PessoaAreaID { get; set; }

        public virtual PessoaArea PessoaArea { get; set; }

        public bool FoiDeferidoOuIndeferido()
        {
            return new[] { ESituacaoRelatoCamara.DEFERIDO, ESituacaoRelatoCamara.INDEFERIDO }.Contains(SituacaoValorID);
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
            else
            {
                switch (SituacaoValorID)
                {
                    case ESituacaoRelatoCamara.DILIGÊNCIA_INTERNA:
                        if (string.IsNullOrEmpty(Motivo))
                            AdicionarQuebraDeRegra($"Para a situação {SituacaoValorID.Descricao()}, informe o motivo!");
                        break;
                    case ESituacaoRelatoCamara.PEDIDO_VISTAS:
                        if (!PessoaAreaID.HasValue)
                            AdicionarQuebraDeRegra($"Para a situação {SituacaoValorID.Descricao()}, informe o conselheiro!");
                        break;
                }
            }

            return EhValido;
        }

        public string ObterParaEnviarEmailOuNotificacao(string camara)
        {
            switch (SituacaoValorID)
            {
                case ESituacaoRelatoCamara.DEFERIDO:
                    return $"Foi deferida pela câmara {camara}";
                case ESituacaoRelatoCamara.INDEFERIDO:
                    return $"Foi indeferida pela câmara {camara}";
                default:
                    throw new ArgumentOutOfRangeException(nameof(SituacaoValorID), SituacaoValorID, null);
            }
        }
    }
}