namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista
{
    using Architecture;
    using ConstantTypes.Financeiro.BancoBrasil;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Linq;

    public class ConsultaListaBoletosBB : BaseEntity
    {
        private readonly string[] _indicadoresPermitidos = { "A", "B" };

        public ConsultaListaBoletosBB(string indicadorSituacao, int agenciaBeneficiario, int contaBeneficiario)
        {
            this.indicadorSituacao = indicadorSituacao?.ToUpper();
            this.agenciaBeneficiario = agenciaBeneficiario;
            this.contaBeneficiario = contaBeneficiario;
        }

        /// <summary>
        /// Situação do boleto. Campo obrigatoriamente MAIÚSCULO.
        /// Domínios:
        /// A - Em Ser
        /// B - Baixados/Protestados/Liquidados
        /// </summary>
        public string indicadorSituacao { get; set; }

        /// <summary>
        /// Domínio:
        /// 1 - Compõe Garantia;
        /// 2 - Não Compõe Garantia;
        /// 4 - Não Compõe Garantia (vencimento superior a 180 dias);
        /// 5 - Não Compõe Garantia (Vedado);
        /// 6 - Em análise;
        /// 7 - Em análise;
        /// 8 - Não Compõe Garantia.
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EContaCaucaoBancoBrasil? contaCaucao { get; set; }

        /// <summary>
        /// Número da agência do beneficiário, sem o dígito verificador. Ex: 452
        /// </summary>
        public int agenciaBeneficiario { get; set; }

        /// <summary>
        /// Número da conta do beneficiário, sem o dígito verificador. Ex: 123873
        /// </summary>
        public int contaBeneficiario { get; set; }

        /// <summary>
        /// Número da carteira do convênio de cobrança. Ex: 35
        /// </summary>
        public int? carteiraConvenio { get; set; }

        /// <summary>
        /// Número da variação da carteira do convênio de cobrança. Ex: 17
        /// </summary>
        public int? variacaoCarteiraConvenio { get; set; }

        /// <summary>
        /// Código para identificar a característica dos boletos dentro das modalidades de cobrança existentes no BB.
        /// Domínio:
        /// 1 - SIMPLES COM REGISTRO
        /// 2 - SIMPLES SEM REGISTRO
        /// 4 - VINCULADA
        /// 6 - DESCONTADA
        /// 8 - FINANCIADA VENDOR
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EModalidadeTituloBancoBrasil? modalidadeCobranca { get; set; }

        /// <summary>
        /// CNPJ do pagador Ex: 123456789012
        /// </summary>
        public int? cnpjPagador { get; set; }

        /// <summary>
        /// Dígito verificador do CNPJ do pagador Ex: 12
        /// </summary>
        public int? digitoCNPJPagador { get; set; }

        /// <summary>
        /// CPF do pagador sem o dígito. Ex: 711285901
        /// </summary>
        public int? cpfPagador { get; set; }

        /// <summary>
        /// Dígito verificador do CPF do pagador. Ex: 82
        /// </summary>
        public int? digitoCPFPagador { get; set; }

        /// <summary>
        /// Data inicial de vencimento do boleto que delimita o período da consulta.
        /// Campo não obrigatório. Se informado Data Início, deixando em branco a Data Fim, o sistema deve assumir a data atual como Data Fim. Ex: 22.04.2020
        /// </summary>
        public string dataInicioVencimento { get; set; }

        /// <summary>
        /// Data final de vencimento do boleto que delimita o período da consulta - deverá ser maior que a data de início. Campo não obrigatório. Se informado, deverá ser preenchido dataInicioVencimento. Ex: 28.04.2020
        /// </summary>
        public string dataFimVencimento { get; set; }

        /// <summary>
        /// Data inicial do registro do boleto que delimita o período da consulta. Ex: 22.04.2020
        /// </summary>
        public string dataInicioRegistro { get; set; }

        /// <summary>
        /// Data final do registro do boleto que delimita o período da consulta - deverá ser maior que a data de início. Campo não obrigatório. Se informado, deverá ser preenchido dataInicioRegistro. Ex: 28.04.2020
        /// </summary>
        public string dataFimRegistro { get; set; }

        /// <summary>
        /// Delimita o período da consulta de boletos liquidados, baixados ou protestados, caso seja informado, no campo codigoEstadoTituloCobranca os códigos 05, 06, 07 ou 09. Ex: 22.04.2020
        /// </summary>
        public string dataInicioMovimento { get; set; }

        /// <summary>
        /// Data final do movimento que delimita o período da consulta de boletos liquidados, baixados ou protestados, caso seja informado, no campo codigoEstadoTituloCobranca os códigos 05, 06, 07 ou 09.
        /// Data fim deverá ser maior que a data de início. Campo não obrigatório. Se informado, deverá ser preenchido dataInicioMovimento. Ex: 28.04.2020
        /// </summary>
        public string dataFimMovimento { get; set; }

        /// <summary>
        /// Código da situação atual do boleto.
        /// Domínios:
        /// 01 - NORMAL
        /// 02 - MOVIMENTO CARTORIO
        /// 03 - EM CARTORIO
        /// 04 - TITULO COM OCORRENCIA DE CARTORIO
        /// 05 - PROTESTADO ELETRONICO
        /// 06 - LIQUIDADO
        /// 07 - BAIXADO
        /// 08 - TITULO COM PENDENCIA DE CARTORIO
        /// 09 - TITULO PROTESTADO MANUAL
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
        public EEstadoTituloCobrancaBancoBrasil? codigoEstadoTituloCobranca { get; set; }

        /// <summary>
        /// Indica se o Boleto está vencido ou não. Campo obrigatoriamente MAIÚSCULO. Domínio: S para boletos vencidos N para boletos não vencidos
        /// </summary>
        public string boletoVencido { get; set; }

        /// <summary>
        /// Somente deve ser utilizado em caso de pesquisas que retornem mais de 300 boletos. Caso o campo RPST "Indicador Continuidade" retorne com o valor "S",
        /// o usuário deve informar o conteúdo do campo RPST "Numero Ultimo Registro" a partir do qual será iniciada nova consulta.
        /// </summary>
        public int? indice { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(indicadorSituacao))
                AdicionarQuebraDeRegra("Obrigatório informar o indicador da situação!");
            else if (!_indicadoresPermitidos.Contains(indicadorSituacao))
                AdicionarQuebraDeRegra($"O indicador da situação deve ser  {string.Join(" ou ", _indicadoresPermitidos.Select(x => x))}!");

            if (agenciaBeneficiario <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a agência do beneficiário!");

            if (contaBeneficiario <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a conta do beneficiário!");

            return EhValido;
        }

        public string MontarParametros()
        {
            var parametros = $"&indicadorSituacao={indicadorSituacao}&agenciaBeneficiario={agenciaBeneficiario}&contaBeneficiario={contaBeneficiario}";

            if (codigoEstadoTituloCobranca.HasValue)
                parametros += $"&codigoEstadoTituloCobranca={(int)codigoEstadoTituloCobranca}";

            if (!string.IsNullOrWhiteSpace(dataInicioMovimento))
                parametros += $"&dataInicioMovimento={dataInicioMovimento}";

            if (contaCaucao.HasValue)
                parametros += $"&contaCaucao={(int)contaCaucao}";

            if (!string.IsNullOrWhiteSpace(dataFimMovimento))
                parametros += $"&dataFimMovimento={dataFimMovimento}";

            if (carteiraConvenio.HasValue)
                parametros += $"&carteiraConvenio={carteiraConvenio}";

            if (variacaoCarteiraConvenio.HasValue)
                parametros += $"&variacaoCarteiraConvenio={variacaoCarteiraConvenio}";

            if (modalidadeCobranca.HasValue)
                parametros += $"&modalidadeCobranca={(int)modalidadeCobranca}";

            if (cnpjPagador.HasValue)
                parametros += $"&cnpjPagador={cnpjPagador}";

            if (digitoCNPJPagador.HasValue)
                parametros += $"&digitoCNPJPagador={digitoCNPJPagador}";

            if (cpfPagador.HasValue)
                parametros += $"&cpfPagador={cpfPagador}";

            if (digitoCPFPagador.HasValue)
                parametros += $"&digitoCPFPagador={digitoCPFPagador}";

            if (!string.IsNullOrWhiteSpace(dataInicioVencimento))
                parametros += $"&dataInicioVencimento={dataInicioVencimento}";

            if (!string.IsNullOrWhiteSpace(dataFimVencimento))
                parametros += $"&dataFimVencimento={dataFimVencimento}";

            if (!string.IsNullOrWhiteSpace(dataInicioRegistro))
                parametros += $"&dataInicioRegistro={dataInicioRegistro}";

            if (!string.IsNullOrWhiteSpace(dataFimRegistro))
                parametros += $"&dataFimRegistro={dataFimRegistro}";

            if (!string.IsNullOrWhiteSpace(boletoVencido))
                parametros += $"&boletoVencido={boletoVencido}";

            if (indice.HasValue)
                parametros += $"&indice={indice}";

            return parametros;
        }
    }
}