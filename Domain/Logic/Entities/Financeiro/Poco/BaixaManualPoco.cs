namespace Domain.Logic.Entities.Financeiro.Poco
{
    using System;
    using System.Collections.Generic;
    using ConstantTypes.Financeiro;

    public class BaixaManualPoco
    {
        public BaixaManualPoco()
        {
            Parcelas = new List<ParcelaBaixaManualPoco>();
        }

        public int TituloID { get; set; }
        public DateTime? DataCredito { get; set; }
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }
        public decimal? Valor { get; set; }
        public string Justificativa { get; set; }
        public int? NaturezaFinanceiraID { get; set; }
        public IEnumerable<ParcelaBaixaManualPoco> Parcelas { get; set; }
    }

    public class ParcelaBaixaManualPoco
    {
        public string NossoNumero { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public decimal Valor { get; set; }
    }
}
