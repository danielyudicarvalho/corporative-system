namespace Application.ViewModel.Financeiro.Boleto.ConsultaPublica
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoConsultaPublicaBoletoViewModel
    {
        public int BoletoID { get; set; }
        public string NossoNumero { get; set; }
        public string PagadorFormatado { get; set; }
        public string NumeroParcelaComTotalParcelas { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataDocumento { get; set; }
        public string Mensagem { get; set; }
        public string MensagemCriteriosCobranca { get; set; }
        public DateTime DataVencimento { get; set; }
        public bool BloqueiaImpressaoManutencao { get; set; }
        public ESituacaoBoleto SituacaoValorID { get; set; }
        public bool PermiteImpressao { get; protected set; }
    }
}