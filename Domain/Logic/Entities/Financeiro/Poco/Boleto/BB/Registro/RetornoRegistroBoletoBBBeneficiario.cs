namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    public class RetornoRegistroBoletoBBBeneficiario 
    {
        /// <summary>
        /// Agência do beneficiário.
        /// </summary>
        public int agencia { get; set; }

        /// <summary>
        /// Número da conta corrente do beneficiário.
        /// </summary>
        public int contaCorrente { get; set; }

        /// <summary>
        /// Código do tipo de endereço do beneficiário.
        /// </summary>
        public int tipoEndereco { get; set; }

        /// <summary>
        /// Nome do logradouro do beneficiário.
        /// </summary>
        public string logradouro { get; set; }

        /// <summary>
        /// Bairro do Beneficiário.
        /// </summary>
        public string bairro { get; set; }

        /// <summary>
        /// Cidade do Beneficiário.
        /// </summary>
        public string cidade { get; set; }

        /// <summary>
        /// Identificador da cidade do beneficiário.
        /// </summary>
        public int codigoCidade { get; set; }

        /// <summary>
        ///   Sigla do Estado do beneficiário.
        /// </summary>
        public string uf { get; set; }

        /// <summary>
        /// Código Postal do Beneficiário.
        /// </summary>
        public int cep { get; set; }

        /// <summary>
        /// Indicador de prova de vida do beneficiário.
        /// </summary>
        public string indicadorComprovacao { get; set; }

    }
}
