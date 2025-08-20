namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    public class RegistroBoletoBBDesconto
    {
        /// <summary>
        /// Como o desconto será concedido, inteiro >= 0, sendo: 0 - SEM DESCONTO, 1 - VLR FIXO ATE A DATA INFORMADA, 2 - PERCENTUAL ATE A DATA INFORMADA, 3 - DESCONTO POR DIA DE ANTECIPACAO.
        /// </summary>
        public int tipo { get; set; }

        /// <summary>
        /// Se tipo > 0, Definir uma data de expiração do desconto, no formato "dd.mm.aaaa".
        /// </summary>
        public string dataExpiracao { get; set; }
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
