namespace Domain.Logic.Entities.Fiscalizacao
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using ConstantTypes.Processo.AutoInfracao;
    using System;

    public class Penalidade : BaseEntity
    {
        public int PenalidadeID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; } // enum
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPF? TipoCriterioCobrancaMinimoPessoaFisicaID { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPF? TipoCriterioCobrancaMaximoPessoaFisicaID { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPJ? TipoCriterioCobrancaMinimoPessoaJuridicaID { get; set; }
        public ETipoCriterioCobrancaAutoInfracaoPJ? TipoCriterioCobrancaMaximoPessoaJuridicaID { get; set; }

        public ETipoCriterioCobrancaProcessoAutoInfracaoPF? TipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID { get; set; }
        public ETipoCriterioCobrancaProcessoAutoInfracaoPF? TipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID { get; set; }
        public ETipoCriterioCobrancaProcessoAutoInfracaoPJ? TipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID { get; set; }
        public ETipoCriterioCobrancaProcessoAutoInfracaoPJ? TipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public ETipoCriterioCobrancaProcessoAutoInfracao? ObterTipoCriterioCobrancaProcessoAutoInfracao(ESituacaoPenalidade situacaoPenalidadeValorID, ETipoPessoa tipoPessoa)
        {
            if (tipoPessoa == ETipoPessoa.FÍSICA)
            {
                if (situacaoPenalidadeValorID == ESituacaoPenalidade.Grau_máximo)
                    return (ETipoCriterioCobrancaProcessoAutoInfracao?)TipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID;

                if (situacaoPenalidadeValorID == ESituacaoPenalidade.Manter_em_grau_mínimo)
                    return (ETipoCriterioCobrancaProcessoAutoInfracao?)TipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID;

                return null;
            }

            if (situacaoPenalidadeValorID == ESituacaoPenalidade.Grau_máximo)
                return (ETipoCriterioCobrancaProcessoAutoInfracao?)TipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID;

            if (situacaoPenalidadeValorID == ESituacaoPenalidade.Manter_em_grau_mínimo)
                return (ETipoCriterioCobrancaProcessoAutoInfracao?)TipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID;

            return null;
        }
    }
}