namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    public class RegistroBoletoBBMulta
    {
        /// <summary>
        /// Como o desconto será concedido, inteiro >= 0, sendo: 0 - Sem multa, 1 - Valor da Multa, 2 - Percentual da Multa.
        /// </summary>
        public int tipo { get; set; }

        /// <summary>
        /// Se tipo > 0, Definir uma data de multa, no formato "dd.mm.aaaa"
        /// </summary>
        public string data { get; set; }
        /// <summary>
        /// Se tipo = 2, definir porcentagem >= 0.00 (formato decimal separado por ".").
        /// </summary>
        public decimal? porcentagem { get; set; }

        /// <summary>
        /// Se tipo = 1, definir valor do juros >= 0.00 (formato decimal separado por ".").
        /// </summary>
        public decimal? valor { get; set; }
    }
}
