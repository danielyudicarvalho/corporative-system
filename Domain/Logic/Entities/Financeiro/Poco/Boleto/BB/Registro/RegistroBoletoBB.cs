namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro
{
    using Architecture;
    using Commons.Util;
    using Financeiro.Boleto;
    public class RegistroBoletoBB : BaseEntity
    {
        public RegistroBoletoBB() { }
        public RegistroBoletoBB(Boleto boleto)
        {
            BoletoID = boleto.BoletoID;
            numeroConvenio = boleto.Convenio.Codigo;
            numeroCarteira = boleto.Convenio.NumeroCarteira ?? 0;
            numeroVariacaoCarteira = boleto.Convenio.Digito ?? 0;
            codigoModalidade = 1;
            dataEmissao = boleto.DataDocumento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            dataVencimento = boleto.DataVencimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            valorOriginal = boleto.Valor;
            indicadorNumeroDiasLimiteRecebimento = "N";
            codigoAceite = "A";
            //codigoTipoTitulo = 99;
            indicadorPermissaoRecebimentoParcial = "N";
            numeroTituloBeneficiario = boleto.BoletoID.ToString();
            numeroTituloCliente = boleto.NossoNumero;
            textoMensagemBloquetoOcorrencia = $"{boleto.Mensagem} </br> {boleto.MensagemCriteriosCobranca}";
            pagador = new RegistroBoletoBBPagador(boleto.PagadorPessoa);
        }

        public int BoletoID { get; set; }

        /// <summary>
        /// Em produção, informar o Número do convênio de Cobrança, com 7 dígitos. CAMPO OBRIGATÓRIO.
        /// </summary>
        public int numeroConvenio { get; set; }

        /// <summary>
        /// Inteiro - Em produção, utilizar o número da carteira do convênio de cobrança. CAMPO OBRIGATÓRIO.
        /// </summary>
        public int numeroCarteira { get; set; }

        /// <summary>
        /// Inteiro - Em produção, utilizar a o número da variação da carteira do convênio de Cobrança. CAMPO OBRIGATÓRIO.
        /// </summary>
        public int numeroVariacaoCarteira { get; set; }


        /// <summary>
        /// Código para identificar a característica dos boletos dentro das modalidades de cobrança existentes no BB. Inteiro, sendo 1 - SIMPLES ou 4 - VINCULADA.CAMPO OBRIGATÓRIO.
        /// </summary>
        public int codigoModalidade { get; set; }

        /// <summary>
        /// Qualquer data, a partir da data atual no formato “dd.mm.aaaa”, entre aspas. CAMPO OBRIGATÓRIO.
        /// </summary>
        public string dataEmissao { get; set; }

        /// <summary>
        /// Qualquer data >= dataEmissao, no formato “dd.mm.aaaa”, entre aspas. CAMPO OBRIGATÓRIO.
        /// </summary>
        public string dataVencimento { get; set; }

        /// <summary>
        /// Valor do boleto no registro. Deve ser maior que a soma dos campos “VALOR DO DESCONTO DO TÍTULO” e “VALOR DO ABATIMENTO DO TÍTULO”, se informados. Informação não passível de alteração após acriação.No caso de emissão com valor equivocado, sugerimos cancelar e emitir novo boleto.CAMPO OBRIGATÓRIO.
        /// </summary>
        public decimal valorOriginal { get; set; }

        /// <summary>
        /// Valor de dedução do boleto >= 0.00.
        /// </summary>
        public decimal? valorAbatimento { get; set; }
        /// <summary>
        /// Quantos dias após a data de emissão do boleto para iniciar o processo de cobrança através de protesto.
        /// </summary>
        public int? quantidadeDiasProtesto { get; set; }

        /// <summary>
        ///Indicador de que o boleto pode ou não ser recebido após o vencimento. Campo não obrigatório. Se não informado, será assumido a informação de limite de recebimento que está definida no convênio.
        ///Quando informado "S", em conjunto com o campo "numeroDiasLimiteRecebimento", será definido a quantidade de dias(corridos) que neste boleto ficará disponível para pagamento após seu vencimento. Obs.: Se neste caso o campo "numeroDiasLimiteRecebimento" ficar com valor zero também será assumido a informação de limite de recebimento que está definida no convênio.
        ///Quando informado "N"está definindo que o boleto NÃO permite pagamento em atraso, portanto só aceitará pagamento até a data do vencimento ou o próximo dia útil, quando o vencimento ocorrer em dia não útil.
        ///Quando informado qualquer valor diferente de "S" ou "N" será assumido a informação de limite de recebimento que está definida no convênio.
        /// </summary>
        public string indicadorNumeroDiasLimiteRecebimento { get; set; }

        /// <summary>
        /// Informar valor inteiro > 0 se o campo indicadorNumeroDiasLimiteRecebimento = "S" Número de dias limite para recebimento.
        /// </summary>
        public int? numeroDiasLimiteRecebimento { get; set; }

        /// <summary>
        /// "A" - ACEITE
        ///"N" - NAO ACEITE
        /// Código para identificar se o boleto de cobrança foi aceito (reconhecimento da dívida pelo Pagador). CAMPO OBRIGATÓRIO.
        /// </summary>
        public string codigoAceite { get; set; }

        /// <summary>
        /// Código para identificar o tipo de boleto de cobrança. Campo Obrigatório. Domínios: 1- CHEQUE 2- DUPLICATA MERCANTIL 3- DUPLICATA MTIL POR INDICACAO 4- DUPLICATA DE SERVICO 5- DUPLICATA DE SRVC P/INDICACAO 6- DUPLICATA RURAL 7- LETRA DE CAMBIO 8- NOTA DE CREDITO COMERCIAL 9- NOTA DE CREDITO A EXPORTACAO 10- NOTA DE CREDITO INDULTRIAL 11- NOTA DE CREDITO RURAL 12- NOTA PROMISSORIA 13- NOTA PROMISSORIA RURAL 14- TRIPLICATA MERCANTIL 15- TRIPLICATA DE SERVICO 16- NOTA DE SEGURO 17- RECIBO 18- FATURA 19- NOTA DE DEBITO 20- APOLICE DE SEGURO 21- MENSALIDADE ESCOLAR 22- PARCELA DE CONSORCIO 23- DIVIDA ATIVA DA UNIAO 24- DIVIDA ATIVA DE ESTADO 25- DIVIDA ATIVA DE MUNICIPIO 31- CARTAO DE CREDITO 32 - BOLETO PROPOSTA 99- OUTROS.
        /// </summary>
        public int? codigoTipoTitulo { get; set; }

        /// <summary>
        /// Descrição do tipo de boleto. Se houver dúvidas com relação ao tipo, consultar as regras da Febraban.
        /// </summary>
        public string descricaoTipoTitulo { get; set; }

        /// <summary>
        /// Código para identificação da autorização de pagamento parcial do boleto. Campo Obrigatório. Domínios: S - SIM N - NÃO
        /// </summary>
        public string indicadorPermissaoRecebimentoParcial { get; set; }


        /// <summary>
        /// Número de identificação do boleto (correspondente ao SEU NÚMERO), no formato STRING.
        /// </summary>
        public string numeroTituloBeneficiario { get; set; }

        /// <summary>
        /// Informações adicionais sobre o beneficiário. String de até 30 caracteres EM MAIÚSCULO
        /// </summary>
        public string textoCampoUtilizacaoBeneficiario { get; set; }


        /// <summary>
        /// Número de identificação do boleto (correspondente ao NOSSO NÚMERO), no formato STRING, com 20 dígitos, que deverá ser formatado da seguinte forma: “000” + (número do convênio com 7 dígitos) + (10 algarismos - se necessário, completar com zeros à esquerda). Campo Obrigatório.
        /// </summary>
        public string numeroTituloCliente { get; set; }

        /// <summary>
        /// Mensagem definida pelo beneficiário para ser impressa no boleto.
        /// </summary>
        public string textoMensagemBloquetoOcorrencia { get; set; }

        /// <summary>
        /// Endereço de e-mail para o qual irá o boleto gerado. Campo NÃO OBRIGATÓRIO.
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// Quantidade de dias para negativar depois do vencimento do boleto. Valor inteiro >= 0.
        /// </summary>
        public int? quantidadeDiasNegativacao { get; set; }

        public RegistroBoletoBBDesconto desconto { get; set; }
        public RegistroBoletoBBDesconto segundoDesconto { get; set; }
        public RegistroBoletoBBDesconto terceiroDesconto { get; set; }
        public RegistroBoletoBBJurosMora jurosMora { get; set; }
        public RegistroBoletoBBMulta multa { get; set; }
        public RegistroBoletoBBPagador pagador { get; set; }
        public RegistroBoletoBBAvalista avalista { get; set; }
        public override bool EstadoValido()
        {
            if (numeroConvenio <= 0)
                AdicionarQuebraDeRegra("Número do convênio não informado!");

            if (numeroCarteira <= 0)
                AdicionarQuebraDeRegra("Número da carteira do convênio não informado!");

            if (numeroVariacaoCarteira <= 0)
                AdicionarQuebraDeRegra("Número da variação da carteira do convênio não informado!");

            if (codigoModalidade <= 0)
                AdicionarQuebraDeRegra("Número da modalidade não informada!");

            if (string.IsNullOrEmpty(dataEmissao))
                AdicionarQuebraDeRegra("Data da emissão não informado!");

            if (string.IsNullOrEmpty(dataVencimento))
                AdicionarQuebraDeRegra("Data de vencimento não informada!");

            if (valorOriginal <= 0)
                AdicionarQuebraDeRegra("Valor original não informado!");

            if (string.IsNullOrEmpty(codigoAceite))
                AdicionarQuebraDeRegra("Código do aceite não informado!");

            if (codigoTipoTitulo <= 0)
                AdicionarQuebraDeRegra("Código do tipo do título não informado!");

            if (string.IsNullOrEmpty(indicadorPermissaoRecebimentoParcial))
                AdicionarQuebraDeRegra("Indicador permissão recebimento parcial não informado!");

            if (string.IsNullOrEmpty(numeroTituloCliente))
                AdicionarQuebraDeRegra("Número do título do cliente não informado!");

            if (pagador == null)
                AdicionarQuebraDeRegra("Pagador não informado!");
            else if (!pagador.EstadoValido())
                AdicionarQuebrasDeRegra(pagador.ObterMensagens());

            return EhValido;
        }
    }
}
