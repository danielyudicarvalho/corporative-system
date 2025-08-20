namespace Domain.Logic.Entities.Financeiro.Poco.Boleto
{
    using System;
    using ConstantTypes.Autenticacao;
    using System.Collections.Generic;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    public class ConsultaBoletoTransmissao
    {
        public ConsultaBoletoTransmissao()
        {
            Boletos = new List<Boleto>();
        }
        public int? BoletoID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public decimal? Valor { get; set; }
        public string NossoNumero { get; set; }
        public int? Quantidade { get; set; }
        public EOperacaoTransmissaoBoletoBanco OperacaoTransmissaoBoleto { get; set; }
        public int BancoID { get; set; }
        public List<Boleto> Boletos { get; set; }
    }
}