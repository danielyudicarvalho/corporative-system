namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    public class RegistroBoletoBBAvalista
    {
        /// <summary>
        /// Tipo do registro do pagador, sendo 1 = Pessoa Física e 2 = Pessoa Jurídica.
        /// </summary>
        public int tipoRegistro { get; set; }

        /// <summary>
        /// Número de registro do pagador.Para o tipo = 1, informar CPF.Para o tipo = 2, informar CNPJ.
        /// </summary>
        public float numeroRegistro { get; set; }

        /// <summary>
        /// Nome de registro dos fiadores.
        /// </summary>
        public string nomeRegistro { get; set; }

    }
}
