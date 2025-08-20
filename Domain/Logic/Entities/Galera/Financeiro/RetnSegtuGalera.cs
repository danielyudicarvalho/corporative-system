namespace Domain.Logic.Entities.Galera.Financeiro
{
    using System;

    public class RetnSegtuGalera
    {
        public int Codigo { get; set; }//`codigo` int(10) unsigned NOT NULL AUTO_INCREMENT,
        public int? CodigoLote { get; set; }//`cod_lote` int(10) DEFAULT NULL,
        public string ControleT { get; set; }//`controle_t` varchar(8) DEFAULT NULL,
        public string ServicoT { get; set; }//`servico_t` varchar(6) DEFAULT NULL,
        public int? CodigoMovimentoT { get; set; }//`codmov_t` int(2) DEFAULT NULL,
        public int? CodigoCedente { get; set; }//`cod_cedente` int(6) DEFAULT NULL,
        public string NossoNumero { get; set; }//`nosso_numero` varchar(18) DEFAULT NULL,
        public DateTime? DataVencimento { get; set; }//`dt_vencimento` date DEFAULT NULL,
        public decimal? ValorTitulo { get; set; }//`vl_titulo` decimal(13,2) DEFAULT NULL,
        public string AgenciaCredoraDigitoVerificador { get; set; }//`agencia_cr_dv` varchar(6) DEFAULT NULL,
        public int? CodigoMoeda { get; set; }//`cod_moeda` int(2) DEFAULT NULL,
        public decimal? ValorTarifa { get; set; }//`vl_tarifa` decimal(13,2) DEFAULT NULL,
        public string MotivoOcorrencia { get; set; }//`motivo_ocorr` varchar(10) DEFAULT NULL,
        public string ControleU { get; set; }//`controle_u` varchar(8) DEFAULT NULL,
        public string ServicoU { get; set; }//`servico_u` varchar(6) DEFAULT NULL,
        public int? CodigoMovimentoU { get; set; }//`codmov_u` int(2) DEFAULT NULL,
        public decimal? ValorAcrescimo { get; set; }//`vl_acresc` decimal(13,2) DEFAULT NULL,
        public decimal? ValorDesconto { get; set; }//`vl_desconto` decimal(13,2) DEFAULT NULL,
        public decimal? ValorAbatimento { get; set; }//`vl_abat` decimal(13,2) DEFAULT NULL,
        public decimal? ValorIof { get; set; }//`vl_iof` decimal(13,2) DEFAULT NULL,
        public decimal? ValorPago { get; set; }//`vl_pago` decimal(13,2) DEFAULT NULL,
        public decimal? ValorLiquido { get; set; }//`vl_liquido` decimal(13,2) DEFAULT NULL,
        public decimal? ValorOutrasDespesas { get; set; }//`vl_outrasdesp` decimal(13,2) DEFAULT NULL,
        public decimal? ValorOutrosCreditos { get; set; }//`vl_outroscred` decimal(13,2) DEFAULT NULL,
        public DateTime? DataOcorrencia { get; set; }//`dt_ocorr` date DEFAULT NULL,
        public DateTime? DataCredito { get; set; }//`dt_credito` date DEFAULT NULL,
        public DateTime? DataDebitoTarifa { get; set; }//`dt_debtarifa` date DEFAULT NULL,
        public string NumeroDocumento { get; set; }//`num_documento` varchar(20) DEFAULT NULL,
        public int? TipoDocumento { get; set; }//`tp_documento` int(3) DEFAULT NULL,
        public int? TipoPessoa { get; set; }//`tp_pessoa` int(3) DEFAULT NULL,
        public int? CdCrea { get; set; }//`cd_crea` int(10) DEFAULT NULL,
        public string Registro { get; set; }//`registro` varchar(20) DEFAULT NULL,
        public string Nome { get; set; }//`nome` varchar(50) DEFAULT NULL,
        public byte Cau { get; set; }//`cau` tinyint(3) unsigned DEFAULT '0',
        public DateTime? DataCadastro { get; set; }//`data_cadastro` date DEFAULT NULL,
    }
}
