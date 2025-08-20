using Core.Logic.ConstantTypes;
using System;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Financeiro
{
    [Serializable]
    public class SolicitacaoBaixaAnuidadeAno
    {
        public int SolicitacaoBaixaAnuidadeAnoID { get; set; }

        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public virtual SolicitacaoBaixaAnuidade SolicitacaoBaixaAnuidade { get; set; }

        public int Ano { get; set; }
        public EUFForaMS? UFRegionalID { get; set; }
        public int TotalParcelas { get; set; }
        public int NumeroParcelasPagas { get; set; }
        public DateTime? DataVencimentoProximaParcela { get; set; }        
    }
}