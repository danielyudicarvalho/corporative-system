using Core.Logic.ConstantTypes;
using System;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    public class NaturezaFinanceira
    {
        public int NaturezaFinanceiraID { get; set; }        
        public string Descricao { get; set; }

        public ENaturezaFinanceira? NaturezaFinanceiraValorID { get; set; }
        
        public int? GrupoParticionamentoID { get; set; }
        public virtual GrupoParticionamento GrupoParticionamento { get; set; }

        public EContaFinanceira? ContaFinanceiraValorID { get; set; }

        public int DebitoPlanoContasContabilID { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabil { get; set; }

        public int CreditoPlanoContasContabilID { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabil { get; set; }

        public int DebitoPlanoContasContabilOrcametarioID { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabilOrcametario { get; set; }
                
        public int CreditoPlanoContasContabilOrcamentarioID { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabilOrcamentario { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}
