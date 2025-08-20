namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista
{
    using Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class RetornoListaBoletoBB
    {
        /// <summary>
        /// example: 00024589070000000412
        /// Número de identificação do boleto (correspondente ao NOSSO NÚMERO), no formato STRING, com 20 dígitos.
        /// Corresponde aos campos numeroTituloCliente (requisição do registro do boleto), numero (resposta do registro) e id (detalhamento do boleto).
        /// </summary>
        public string numeroBoletoBB { get; set; }

        /// <summary>
        /// example: Mvto. Cartorio
        /// Texto da situação atual do boleto.Possíveis valores de retorno:
        /// Normal(normal);
        /// Movto Cartorio(No Movimento Para Cartório);
        /// Em Cartorio(Em Cartorio);
        /// Ocor.Cartorio(Com Ocorrencia de Cartorio);
        /// Baixa/Protesto(Baixado/Protestado);
        /// Liquidado(Liquidado);
        /// Baixado(Baixado);
        /// Pend Movto Cart(Pendente Movimento Cartorio);
        /// Baixado/Protest(Titulo Baixado/Protestado);
        /// Baixado/Pg Crto(Titulo Baixado/pago em cartorio);
        /// Liquid/Protest(Titulo Liquidado/Protestado);
        /// Liquid/Pg Crto(Titulo Liquidado/PgCrto);
        /// Prot.Agd.Baixa(Titulo Protestado Aguardando Baixa);
        /// Em liquidacao(Titulo em Liquidacao);
        /// Agendado(Titulo Agendado);
        /// Creditado(Titulo Creditado);
        /// Pg.Chq Ag.Lqdc(Pago em Cheque - Aguard.Liquidacao);
        /// Pago Parcial(Pago Parcialmente);
        /// Cred Pg.Parcial(Pago Parcialmente Creditado);
        /// Excl.logica(Exclusao Logica (D460));
        /// Estornado(Estornado);
        /// </summary>
        public string estadoTituloCobranca { get; set; }

        /// <summary>
        /// example: 01.05.2020 Data de registro do boleto.
        /// </summary>
        public string dataRegistro { get; set; }

        /// <summary>
        /// example: 01.05.2020 Data de vencimento do boleto
        /// </summary>
        public string dataVencimento { get; set; }

        /// <summary>
        /// example: 01.05.2020 Data do evento que baixou, protestou ou liquidou o boleto.No caso de títulos vigentes, ainda que vencidos, equivale a data de registro.
        /// </summary>
        public string dataMovimento { get; set; }

        /// <summary>
        /// example: 1000 Valor do boleto no registro.
        /// </summary>
        public decimal valorOriginal { get; set; }

        /// <summary>
        /// xample: 10000 Valor atualizado do boleto.
        /// </summary>
        public decimal valorAtual { get; set; }

        /// <summary>
        /// example: 9000 Valor pago pelo sacado.
        /// </summary>
        public decimal valorPago { get; set; }

        /// <summary>
        /// example: 0 Código do contrato entre o Banco do Brasil e a empresa cliente.
        /// </summary>
        public int contrato { get; set; }

        /// <summary>
        /// example: 17 Número da carteira do convênio de cobrança.
        /// </summary>
        public int carteiraConvenio { get; set; }

        /// <summary>
        /// example: 27 Número da variação da carteira do convênio de cobrança.
        /// </summary>
        public int variacaoCarteiraConvenio { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EEstadoTituloCobrancaBancoBrasil codigoEstadoTituloCobranca { get; set; }

        /// <summary>
        /// example: 01.05.2020 Data do crédito dos valores ao beneficiário
        /// </summary>
        public string dataCredito { get; set; }
    }
}