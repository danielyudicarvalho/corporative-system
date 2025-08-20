namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    public class RegistroBoletoBBJurosMora
    {
        /// <summary>
        /// Código utilizado pela FEBRABAN para identificar o tipo de taxa de juros, sendo: 0 - DISPENSAR, 1 - VALOR DIA ATRASO, 2 - TAXA MENSAL, 3 - ISENTO.
        /// </summary>
        public int tipo { get; set; }

        /// <summary>
        /// Se tipo = 2, definir uma porcentagem de desconto >= 0.00 (formato decimal separado por ".").
        /// </summary>
        public decimal? porcentagem { get; set; }

        /// <summary>
        /// Se tipo = 1, definir um valor de desconto >= 0.00 (formato decimal separado por ".").
        /// </summary>
        public decimal? valor { get; set; }

    }
}
