namespace Wcf.DataContract.ConfeaService
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Domain.Logic.ConstantTypes;
    using Architecture;

    [DataContract]
    public class ConsultaAnuidadeConfea : RetornoBase
    {
        public int Ano { get; set; }
        public string Rnp { get; set; }
        public string Situacao { get; set; }
        public string CodigoCrea { get; set; }
        public int? qtdParcelas { get; set; }
        public ESituacaoPagamento? SituacaoPagamentoValorID
        {
            get
            {
                return Situacao == "A" ? ESituacaoPagamento.Aberto : Situacao == "D" ? ESituacaoPagamento.Débito :
                    Situacao == "I" ? ESituacaoPagamento.Isento : Situacao == "Q" ? ESituacaoPagamento.Quite : Situacao == "R" ? ESituacaoPagamento.Remido : (ESituacaoPagamento?)null;
            }
            set { SituacaoPagamentoValorID = value; }
        }
    }
}