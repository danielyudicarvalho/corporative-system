namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Administracao;
    using Architecture;
    using ConstantTypes;
    using System;

    public class AprovacaoAdReferendum : BaseEntity
    {
        public int AprovacaoAdReferendumID { get; set; }
        public ESituacaoAprovacaoAdReferendum SituacaoValorID { get; set; }
        public string Motivo { get; set; }
        public int? PessoaAreaIDNovoRelator { get; set; }

        public virtual PessoaArea NovoRelator { get; set; }

        public string ObterParaEnviarEmailOuNotificacao(string camara)
        {
            switch (SituacaoValorID)
            {
                case ESituacaoAprovacaoAdReferendum.DEFERIR:
                    return $"Teve a sua aprovação ad referendum deferida pela câmara {camara}";
                case ESituacaoAprovacaoAdReferendum.INDEFERIR:
                    return $"Teve a sua aprovação ad referendum indeferida pela câmara {camara}";
                case ESituacaoAprovacaoAdReferendum.DILIGÊNCIA:
                    return $"Foi diligenciado pela câmara {camara}";
                //case ESituacaoAprovacaoAdReferendum.COLOCAR_EM_VOTAÇÃO_NA_CÂMARA:
                //    return "Foi colocado em votação na câmara";
                //case ESituacaoAprovacaoAdReferendum.DEFINIR_UM_NOVO_RELATOR:
                //    return "Foi atualizado para receber um novo relator";
                default:
                    throw new ArgumentOutOfRangeException(nameof(SituacaoValorID), SituacaoValorID, null);
            }
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void EstadoValidoPorSituacao()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
            else
            {
                switch (SituacaoValorID)
                {
                    case ESituacaoAprovacaoAdReferendum.DILIGÊNCIA:
                        if (string.IsNullOrEmpty(Motivo))
                            AdicionarQuebraDeRegra("Para situação diligência, informe o motivo!");
                        break;
                    case ESituacaoAprovacaoAdReferendum.DEFINIR_UM_NOVO_RELATOR:
                        if (PessoaAreaIDNovoRelator == null || PessoaAreaIDNovoRelator <= 0)
                            AdicionarQuebraDeRegra("Informe o novo relator!");
                        break;
                }
            }
        }
    }
}