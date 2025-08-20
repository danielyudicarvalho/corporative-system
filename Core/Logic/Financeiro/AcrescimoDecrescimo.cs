using Core.Logic.ConstantTypes;
using System;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    public class AcrescimoDecrescimo
    {
        public int AcrescimoDecrescimoID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public EAcrescimoDecrescimo AcrescimoDecrescimoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int? NaturezaFinanceiraID { get; set; }
        public decimal Porcentagem { get; set; }

        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual  NaturezaFinanceira NaturezaFinanceira { get; set; }
    }
}