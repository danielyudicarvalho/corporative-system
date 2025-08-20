namespace Application.ViewModel.Financeiro.Boleto
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Runtime.Serialization;

    public class ResultadoBoletoEmAbertoViewModel
    {
        public int BoletoID {  get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public bool GeradoManual { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoBoleto SituacaoValorID { get; set; }
        public string Mensagem { get; set; }
        public string MensagemCriteriosCobranca { get; set; }
        public string LinhaDigitavel { get; set; }
        public bool Selecionado { get; set; }


        [DataMember]
        public string titulo => $"{Mensagem.RemoveTagHtml()}{MensagemCriteriosCobranca.RemoveTagHtml()}";

        [DataMember]
        public decimal valor => Valor;

        [DataMember]
        public string vencimento => DataVencimento.ToString("yyyy-MM-dd");

        [DataMember]
        public string linha_digitavel => LinhaDigitavel;

        [DataMember]
        public string codigo => BoletoID.ToString();




    }
}