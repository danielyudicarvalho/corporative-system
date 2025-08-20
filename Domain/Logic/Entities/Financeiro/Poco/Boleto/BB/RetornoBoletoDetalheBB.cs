namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB
{
    using ConstantTypes.Financeiro.BancoBrasil;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class RetornoBoletoDetalheBB : BaseRetornoBoletoBB
    {
        [JsonIgnore]
        public int BoletoBancoBrasilLogApiID { get; set; }

        [JsonIgnore]
        public int BoletoID { get; set; }

        /// <summary>
        /// Campo correpondente à linha digitável do boleto.
        /// </summary>
        public string codigoLinhaDigitavel { get; set; }

        /// <summary>
        /// Código da situação atual do boleto.
        /// Domínios:
        /// 1 - NORMAL
        /// 2 - MOVIMENTO CARTORIO
        /// 3 - EM CARTORIO
        /// 4 - TITULO COM OCORRENCIA DE CARTORIO
        /// 5 - PROTESTADO ELETRONICO
        /// 6 - LIQUIDADO
        /// 7 - BAIXADO
        /// 8 - TITULO COM PENDENCIA DE CARTORIO
        /// 9 - TITULO PROTESTADO MANUAL
        /// 10 - TITULO BAIXADO/PAGO EM CARTORIO
        /// 11 - TITULO LIQUIDADO/PROTESTADO
        /// 12 - TITULO LIQUID/PGCRTO
        /// 13 - TITULO PROTESTADO AGUARDANDO BAIXA
        /// 14 - TITULO EM LIQUIDACAO
        /// 15 - TITULO AGENDADO
        /// 16 - TITULO CREDITADO
        /// 17 - PAGO EM CHEQUE - AGUARD.LIQUIDACAO
        /// 18 - PAGO PARCIALMENTE
        /// 19 - PAGO PARCIALMENTE CREDITADO
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EEstadoTituloCobrancaBancoBrasil codigoEstadoTituloCobranca { get; set; }

        /// <summary>
        /// Valor do boleto no registro.
        /// </summary>
        public decimal valorOriginalTituloCobranca { get; set; }

        /// <summary>
        /// Código para identificação das ocorrências de retorno do cartório.
        /// Domínios:
        /// 0 - TITULO PROTOCOLADO - ANTIGO "TEC"
        /// 1 - TITULO PAGO EM CARTORIO
        /// 2 - TITULO PROTESTADO - ANTIGO "DDP"
        /// 3 - TITULO RETIRADO CARTORIO - ANT.DDS
        /// 4 - TITULO SUSTADO JUDICIALMENTE
        /// 5 - TITULO RECUSADO SEM CUSTAS
        /// 6 - TITULO RECUSADO COM CUSTAS
        /// 7 - TITULO PAGO LIQUIDACAO CONDICIONAL
        /// 8 - TITULO ACEITO
        /// 9 - CUSTAS DE EDITAL
        /// 20 - LQ.CARTORIO AG.SEMI-AUTOM.
        /// 21 - CHQ DEVOLV. TIT.ENC.PROT.
        /// 22 - TITULO SUSTADO DEFINITIVO
        /// 23 - RETIRADA APÓS SUSTAÇÃO JUDICIAL
        /// 59 - PAGTO CONDICIONAL VIA SELTEC
        /// 60 - TITULO PAGO EM CARTORIO-SELTEC
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EOcorrenciaCartorioBancoBrasil? codigoOcorrenciaCartorio { get; set; }

        /// <summary>
        /// Código para identificação do tipo de liquidação.
        /// Domínios:
        /// 1 CAIXA
        /// 2 VIA COMPE
        /// 3 EM CARTORIO
        /// 4 EM CARTORIO - SEM EXISTENCIA 17 POS
        /// 5 TITULO EM LIQUIDACAO - ORIGEM AGE
        /// 6 TITULO EM LIQUIDACAO - PGT
        /// 7 BANCO POSTAL
        /// 8 TITULO LIQUIDADO VIA COMPE/STR
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public ETipoLiquidacaoBancoBrasil? codigoTipoLiquidacao { get; set; }

        /// <summary>
        /// Data a qual será creditado o valor inerente ao título (este campo só será preenchido após a liquidação, ou seja, após codigoEstadoTituloCobranca = 6).
        /// </summary>
        public string dataCreditoLiquidacao { get; set; }

        /// <summary>
        /// Data para a qual foi agendado o recebimento/pagamento do título.
        /// </summary>
        public string dataRecebimentoTitulo { get; set; }

        /// <summary>
        /// Valor pago
        /// </summary>
        public decimal? valorPagoSacado { get; set; }

        /// <summary>
        /// Valor líquido creditado ao beneficiário
        /// </summary>
        public decimal? valorCreditoCedente { get; set; }

        /// <summary>
        /// Nome que identifica a pessoa, física ou jurídica, a qual se quer fazer referência
        /// </summary>
        public string nomeSacadoCobranca { get; set; }

        /// <summary>
        /// Texto referente a localização da rua/avenida, número, complemento para entrega de correspondência
        /// </summary>
        public string textoEnderecoSacadoCobranca { get; set; }

        /// <summary>
        /// Texto referente ao bairro para entrega de correspondência
        /// </summary>
        public string nomeBairroSacadoCobranca { get; set; }

        /// <summary>
        /// Texto referente ao nome do município componente do endereço utilizado para entrega de correspondência
        /// </summary>
        public string nomeMunicipioSacadoCobranca { get; set; }

        /// <summary>
        /// Código do estado, unidade da federação componente do endereço utilizado para entrega de correspondência
        /// </summary>
        public string siglaUnidadeFederacaoSacadoCobranca { get; set; }

        /// <summary>
        /// Código adotado pelos Correios, para identificação de logradouros
        /// </summary>
        public int numeroCepSacadoCobranca { get; set; }

        /// <summary>
        /// Mensagem para ser impressa no boleto
        /// </summary>
        public string textoMensagemBloquetoTitulo { get; set; }

        /// <summary>
        /// Código para identificação da forma de pagamento e do canal onde foi pago o boleto. Composto por 3 dígitos.
        /// O primeiro dígito é:
        /// 1 Espécie
        /// 2 Débito em conta
        /// 3 Cartão de crédito
        /// 4 Cheque
        /// Os dois últimos:
        /// 01 Agencias - Postos tradicionais
        /// 02 Terminal de Auto-atendimento
        /// 03 Internet(home / office banking)
        /// 05 Correspondente bancário
        /// 06 Central de atendimento(Call Center)
        /// 07 Arquivo Eletrônico
        /// 08 DDA
        /// </summary>
        public int? codigoCanalPagamento { get; set; }

        /// <summary>
        /// Código para identificar o tipo de boleto de cobrança
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public ETipoTituloCobrancaBancoBrasil codigoTipoTituloCobranca { get; set; }
    }
}