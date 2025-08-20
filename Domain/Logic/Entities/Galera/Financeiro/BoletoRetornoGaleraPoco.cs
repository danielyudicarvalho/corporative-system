using System;

namespace Domain.Logic.Entities.Galera.Financeiro
{
    public class BoletoRetornoGaleraPoco
    {
        public BoletoRetornoGaleraPoco()
        {

        }

        public int Codigo { get; set; } //`codigo` int(10) unsigned NOT NULL AUTO_INCREMENT COMMENT 'chave primária',
        public string TipoPessoa { get; set; }//`tp_pessoa` char(1) NOT NULL DEFAULT '0' COMMENT 'tipo de pessoa F-Fisica/ J-Juridica/ 0-Nao informado',
        public int CodigoPessoa { get; set; } //`cd_pessoa` int(10) NOT NULL DEFAULT '0' COMMENT 'codigo da pessoa (para profissional ou empresa)',
        public string Registro { get; set; } //`registro` varchar(20) NOT NULL DEFAULT '' COMMENT 'registro do profissional ou empresa',
        public string Nome { get; set; } //`nome` varchar(80) NOT NULL DEFAULT '' COMMENT 'nome ou razao social',
        public int TipoDocumento { get; set; } //`tp_documento` tinyint(3) NOT NULL DEFAULT '0' COMMENT 'tipo de documento',
        public string NumeroDocumento { get; set; } //`num_documento` varchar(20) NOT NULL DEFAULT '' COMMENT 'numero do documento',
        public string NossoNumero { get; set; } //`nosso_numero` varchar(18) NOT NULL DEFAULT '' COMMENT 'nosso numero + dv',
        public decimal ValorDocumento { get; set; }//`valor_documento` decimal(11,2) NOT NULL DEFAULT '0.00' COMMENT 'valor do documento',
        public DateTime? DataPagamento { get; set; } //`data_pagamento` date NOT NULL DEFAULT '0000-00-00' COMMENT 'data de pagamento',
        public decimal ValorPago { get; set; }//`valor_pago` decimal(11,2) NOT NULL DEFAULT '0.00' COMMENT 'valor pago',
        public DateTime? DataCredito { get; set; } //`data_credito` date NOT NULL DEFAULT '0000-00-00' COMMENT 'data do credito',
        public int SeParticao { get; set; }//`se_particao` tinyint(1) NOT NULL DEFAULT '0' COMMENT 'faz a particao? 1-SIM',
        public int OkParticao { get; set; }//`ok_particao` tinyint(3) unsigned NOT NULL DEFAULT '0' COMMENT 'confirmacao se o valor esta na particao',
        public string Cau { get; set; }//`cau` char(1) DEFAULT '0',
        public int TipoConvenio { get; set; } //`tp_convenio` tinyint(4) NOT NULL DEFAULT '0' COMMENT 'codigo do tipo de convenio',
        public string Titulo { get; set; } //`titulo` varchar(7) NOT NULL DEFAULT '0' COMMENT 'somente convenio anuidades',
        public decimal CapitalSocial { get; set; } //`capital_social` decimal(11,2) NOT NULL DEFAULT '0.00' COMMENT 'somente convenio anuidades',
        public int FaixaNivel { get; set; } //`faixa_nivel` tinyint(3) unsigned NOT NULL DEFAULT '0' COMMENT 'somente convenio anuidades',
        public int NumeroRetorno { get; set; }//`num_retorno` int(10) NOT NULL DEFAULT '0' COMMENT 'numero do codigo de retorno',
        public DateTime DataCadastro { get; set; } //`data_cadastro` date NOT NULL DEFAULT '0000-00-00',
    }
}
