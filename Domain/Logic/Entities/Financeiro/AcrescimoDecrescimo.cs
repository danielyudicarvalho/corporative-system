namespace Domain.Logic.Entities.Financeiro
{
    using System;
    using ConstantTypes.Financeiro;
    using Architecture;
    using Commons.Util;
    using System.Linq;
    public class AcrescimoDecrescimo : BaseEntity
    {
        public AcrescimoDecrescimo() { }

        public AcrescimoDecrescimo(int acrescimoDecrescimoID, int criterioCobrancaID, EAcrescimoDecrescimo acrescimoDecrescimoValorID, DateTime dataInicio, DateTime dataFim, int? naturezaFinanceiraID, decimal porcentagem)
        {
            AcrescimoDecrescimoID = acrescimoDecrescimoID;
            CriterioCobrancaID = criterioCobrancaID;
            AcrescimoDecrescimoValorID = acrescimoDecrescimoValorID;
            DataInicio = dataInicio;
            DataFim = dataFim;
            NaturezaFinanceiraID = naturezaFinanceiraID;
            Porcentagem = porcentagem;
        }

        public int AcrescimoDecrescimoID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public EAcrescimoDecrescimo AcrescimoDecrescimoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int? NaturezaFinanceiraID { get; set; }
        public decimal Porcentagem { get; set; }
        public int? CriterioID { get; set; }

        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
        public virtual CriterioCobranca Criterio { get; set; }

        internal bool EhAcrescimo2Via()
        {
            return new[]
            {
                EAcrescimoDecrescimo.Multa_Moratória_2ª_Via,
                EAcrescimoDecrescimo.Juros_Mora_2ª_Via,
                EAcrescimoDecrescimo.Recalculo_INPC
            }.Contains(AcrescimoDecrescimoValorID);
        }

        public void VerificaSePossuiCriterioENaturezaFinanceira()
        {
            if (Criterio == null)
            {
                AdicionarQuebraDeRegra($"O critério de {AcrescimoDecrescimoValorID.Descricao()} não está configurado no acrescimo/decrescimo do critério de cobrança!");
                return;
            }

            if (NaturezaFinanceira == null)
                AdicionarQuebraDeRegra($"A natureza financeira de {AcrescimoDecrescimoValorID.Descricao()} não está configurada no acrescimo/decrescimo do critério de cobrança!");
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}