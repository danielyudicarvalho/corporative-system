namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa
{
    public class RetornoBaixaBoletoBB : BaseRetornoBoletoBB
    {
        public int BoletoID { get; set; }
        public string nossoNumero { get; set; }
        public string numeroConvenio { get; set; }
        public string numeroContratoCobranca { get; set; }
        public string dataBaixa { get; set; }
        public string horarioBaixa { get; set; }
    }
}
