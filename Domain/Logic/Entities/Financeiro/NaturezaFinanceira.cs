namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System;

    public class NaturezaFinanceira : BaseEntity
    {
        public int NaturezaFinanceiraID { get; set; }
        public string Descricao { get; set; }
        public ENaturezaFinanceiraValor? NaturezaFinanceiraValorID { get; set; }
        public int? GrupoParticionamentoID { get; set; }
        public EContaFinanceira? ContaFinanceiraValorID { get; set; }
        public int DebitoPlanoContasContabilID { get; set; }
        public int CreditoPlanoContasContabilID { get; set; }
        public int? DebitoPlanoContasContabilOrcamentarioID { get; set; }
        public int? CreditoPlanoContasContabilOrcamentarioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual GrupoParticionamento GrupoParticionamento { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabil { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabil { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabilOrcamentario { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabilOrcamentario { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return Descricao;
        }
    }
}