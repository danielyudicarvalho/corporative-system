namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    using System.Collections.Generic;
    public class RetornoRegistroBoletoBB : BaseRetornoBoletoBB
    {
        public int BoletoID { get; set; }
        /// <summary>
        /// Identificador exclusivo do boleto.
        /// </summary>
        public string numero { get; set; }
        /// <summary>
        /// Características do serviço de boleto bancário e como ele deve ser tratado pelo banco.
        /// </summary>
        public int numeroCarteira { get; set; }
        /// <summary>
        /// Número de variação do portfólio do boleto.
        /// </summary>
        public int numeroVariacaoCarteira { get; set; }


        /// <summary>
        /// Identificação do cliente.
        /// </summary>
        public int codigoCliente { get; set; }

        /// <summary>
        /// Linha digitável do boleto.
        /// </summary>

        public string linhaDigitavel { get; set; }

        /// <summary>
        /// Define o código de barras numérico do boleto.
        /// </summary>
        public string codigoBarraNumerico { get; set; }

        /// <summary>
        /// Define o número do contrato de cobrança do boleto.
        /// </summary>
        public int numeroContratoCobranca { get; set; }

        /// <summary>
        /// Quantidade de ocorrências para negativação no órgão protetor de crédito.
        /// </summary>
        public int quantidadeOcorrenciasNegativacao { get; set; }

        public RetornoRegistroBoletoBBBeneficiario beneficiario { get; set; }
        public List<RetornoRegistroBoletoBBOcorrenciaNegativacao> listaOcorrenciasNegativacao { get; set; } = new List<RetornoRegistroBoletoBBOcorrenciaNegativacao>();


    }
}
