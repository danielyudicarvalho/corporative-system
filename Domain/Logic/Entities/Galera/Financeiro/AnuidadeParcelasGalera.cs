namespace Domain.Logic.Entities.Galera.Financeiro
{
    using System;

    public class AnuidadeParcelasGalera
    {
        public int Sequencial { get; set; }//`sequencial` int(10) NOT NULL DEFAULT '0',
        public int Codigo { get; set; }//`codigo` int(10) DEFAULT '0',
        public string NossoNumero { get; set; }//`nosso_numero` varchar(18) NOT NULL DEFAULT '',
        public string Tipo { get; set; }//`tipo` enum('P','E') NOT NULL DEFAULT 'E',
        public byte NumeroParcela { get; set; }//`nrpar` tinyint(2) NOT NULL DEFAULT '0',
        public byte QuantidadePaga { get; set; }//`qtpa` tinyint(2) NOT NULL DEFAULT '0',
        public DateTime? VePa { get; set; }//`vepa` date NOT NULL DEFAULT '0000-00-00',
        public DateTime? DataPagamento { get; set; }//`dtpg` date NOT NULL DEFAULT '0000-00-00',
        public string NumeroRecibo { get; set; }//`nrec` varchar(20) NOT NULL DEFAULT '',
        public decimal? ValorRecebido { get; set; }//`valr` decimal(11,2) NOT NULL DEFAULT '0.00',
        public decimal? Valor { get; set; }//`valor` decimal(11,2) NOT NULL DEFAULT '0.00',
        public string Observacao { get; set; }//`obs` text,
        public string LocPar { get; set; }//`locpar` enum('B','C') NOT NULL DEFAULT 'C',
        public string Registro { get; set; }//`registro` varchar(15) NOT NULL DEFAULT '',
        public string Nome { get; set; }//`nome` varchar(60) NOT NULL DEFAULT '',
        public string CodigoTitulo { get; set; }//`codtitulo` varchar(10) NOT NULL DEFAULT '0',
        public string CpfCnpj { get; set; }//`cpf_cnpj` varchar(14) NOT NULL DEFAULT '',
        public int Idade { get; set; }//`idade` smallint(5) unsigned NOT NULL DEFAULT '0',
        public string Sexo { get; set; }//`sexo` char(1) NOT NULL DEFAULT '',
        public byte Contribuicao { get; set; }//`contribuicao` tinyint(3) unsigned NOT NULL DEFAULT '0' COMMENT 'desconto por tempo de contribuicao',
        public decimal? CapitalSocial { get; set; }//`capital_social` decimal(11,2) NOT NULL DEFAULT '0.00',
        public DateTime? DataCadastro { get; set; }//`data_cad` date NOT NULL DEFAULT '0000-00-00',
        public byte TipoParcela { get; set; }//`tipoparcela` tinyint(2) NOT NULL DEFAULT '0',
        public int Exercicio { get; set; }//`exercicio` int(4) NOT NULL DEFAULT '0',
        public string CodigoBarras { get; set; }//`codigo_barras` varchar(50) NOT NULL DEFAULT '',
        public string LinhaDigitavel { get; set; }//`linha_digitavel` varchar(60) NOT NULL DEFAULT '',
    }
}
