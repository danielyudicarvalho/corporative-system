using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    public class CriterioCobranca
    {
        public int CriterioCobrancaID { get; set; }
        
        public int? NaturezaFinanceiraID { get; set; } // se estiver null, sua natureza estará na faixa criterio cobranca
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }

        public int TipoCriterioCobrancaID { get; set; }
        public virtual TipoCriterioCobranca TipoCriterioCobranca { get; set; }

        public ECobranca? CobrancaValorID { get; set; }
        public decimal? Valor { get; set; }
        public decimal? ValorComDesconto { get; set; }
        public int QuantidadeMaximaParcelamento { get; set; }

        public string TabelaFaixaReferencia { get; set; }
        public string CampoRetornoFaixaReferencia { get; set; }
        public string CampoPrimaryKeyFaixaReferencia { get; set; }

        public int AnoReferencia { get; set; }
        public int QuantidadeDiasAVencer { get; set; }

        public bool ValorMutavel { get; set; }
        public bool PermiteBoletoManual { get; set; }        

        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ICollection<FaixaCriterioCobranca> Faixas { get; set; }
        public virtual ICollection<AcrescimoDecrescimo> AcrescimosDecrescimos { get; set; }

        public virtual ICollection<ServicoCriterioCobranca> ServicosCriterioCobranca { get; set; }
    }
}
