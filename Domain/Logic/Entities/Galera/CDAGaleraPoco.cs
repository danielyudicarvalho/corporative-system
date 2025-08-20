namespace Domain.Logic.Entities.Galera
{
    using System;

    public class CDAGaleraPoco
    {
        public long Codigo { get; set; }
        public string CpfCnpj { get; set; }
        public string NumeroCertidao { get; set; }
        public string NumeroProcesso { get; set; }
        public DateTime DataEmissao { get; set; }
        public decimal Valor { get; set; }

        //`codigo` int (10) unsigned NOT NULL AUTO_INCREMENT,
        //`codpro` int (10) unsigned NOT NULL DEFAULT '0',
        //`numero_processo` varchar(20) NOT NULL DEFAULT '',
        //`numero_certidao` varchar(10) NOT NULL DEFAULT '',
        //`data` date NOT NULL DEFAULT '0000-00-00',
        //`livro` varchar(5) NOT NULL DEFAULT '',
        //`folha` varchar(5) NOT NULL DEFAULT '',
        //`nome` varchar(60) NOT NULL DEFAULT '',
        //`co_resp` varchar(14) NOT NULL DEFAULT '',
        //`endereco` varchar(80) NOT NULL DEFAULT '',
        //`cidade` varchar(30) NOT NULL DEFAULT '',
        //`uf` char (2) NOT NULL DEFAULT '',
        //`cep` varchar(8) NOT NULL,
        //`natureza` char (1) NOT NULL DEFAULT '',
        //`valor_orig` decimal (10,2) NOT NULL DEFAULT '0.00',
        //`valor` decimal (10,2) NOT NULL DEFAULT '0.00',
        //`qtde` decimal (10,2) NOT NULL DEFAULT '0.00',
        //`data_infracao` date NOT NULL DEFAULT '0000-00-00',
        //`data_termoinicial` date NOT NULL DEFAULT '0000-00-00',
        //`alinea` char (1) NOT NULL DEFAULT '',
        //`artigo` char (3) NOT NULL DEFAULT '',
        //`lei` varchar(15) NOT NULL DEFAULT '',
        //`outra` varchar(60) NOT NULL DEFAULT '',
        //`distrib` varchar(30) NOT NULL DEFAULT '',
        //`data_dist` date NOT NULL DEFAULT '0000-00-00',
        //`comarca` varchar(50) NOT NULL,
        //`vara` varchar(20) NOT NULL DEFAULT '',
        //`obs` text,
        //`situacao` char (1) NOT NULL DEFAULT '0',
        //`emitir` char (1) NOT NULL DEFAULT '0',
        //`data_emissao` date NOT NULL DEFAULT '0000-00-00',
        //`data_ultatualizacao` date NOT NULL DEFAULT '0000-00-00',
        //`data_cadastro` date NOT NULL DEFAULT '0000-00-00',
        //PRIMARY KEY(`codigo`),
        //UNIQUE KEY `codigo` (`codigo`),
        //KEY `codpro` (`codpro`),
        //KEY `numero_processo` (`numero_processo`),
        //KEY `numero_certidao` (`numero_certidao`),
        //KEY `nome` (`nome`),
        //KEY `data_cadastro` (`data_cadastro`),
        //KEY `data` (`data`),
        //KEY `situacao` (`situacao`),
        //KEY `emitir` (`emitir`),
        //KEY `co_resp` (`co_resp`)
    }
}