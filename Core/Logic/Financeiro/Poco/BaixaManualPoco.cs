using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro.Poco
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class BaixaManualPoco
    {
        public BaixaManualPoco()
        {
            Boletos = new List<Boleto>();
        }

        public int TituloID { get; set; }
        public DateTime? DataMovimento { get; set; }
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }
        public decimal? Valor { get; set; }
        public string Justificativa { get; set; }
        public int? NaturezaFinanceiraID { get; set; }
        public IEnumerable<Boleto> Boletos { get; set; }
    }
}
