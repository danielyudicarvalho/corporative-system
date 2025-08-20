using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Financeiro
{
    [Serializable]
    public class SolicitacaoBaixaAnuidadeQuestionario
    {
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public virtual SolicitacaoBaixaAnuidade SolicitacaoBaixaAnuidade { get; set; }

        public bool? PossuiaRegistroAtivoAnoAnterior { get; set; }

        // PossuiaRegistroAtivoAnoAnterior SIM

        public bool? EstaPagoAnuidadeAnoAnterior { get; set; }
        
        // EstaPagoAnuidadeAnoAnterior SIM
        public bool? EstaPagandoAnuidadeAtualJunto { get; set; }

        public int? TotalParcelasAnuidadeAnterior { get; set; }
        public int? QuantidadeParcelasPagasAnuidadeAnterior { get; set; }
        
        // caso qtd total menor que qtd paga
        public DateTime? ProxDataVencimentoAnuidadeAnterior { get; set; }
        

        // PossuiaRegistroAtivoAnoAnterior SIM E EstaPagandoAnuidadeAtualJunto NÃO
        // PossuiaRegistroAtivoAnoAnterior NAO

        public bool? PagouAnuidadeAtual { get; set; }
        public int? TotalParcelasAnuidadeAtual { get; set; }
        public int? QuantidadeParcelasPagasAnuidadeAtual { get; set; }

        // caso qtd total menor que qtd paga
        public DateTime? ProxDataVencimentoAnuidadeAtual { get; set; }        
    }
}