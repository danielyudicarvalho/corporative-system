namespace Core.Logic.Financeiro.Poco.Anuidade
{
    using System;

    public class ParcelaAnuidadePoco
    {
        public int Parcela { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
    }
}
