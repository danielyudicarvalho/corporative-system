using System;

namespace Domain.Logic.Entities.Galera.Financeiro
{
    public class BoletoGaleraPoco
    {
        public int Numero { get; set; }//`numero` int(10) unsigned NOT NULL auto_increment,

        public string TipoEmissao { get; set; }//`tipoemissao` enum('0','1','2') NOT NULL default '2',
        public string Registro { get; set; }//`registro` varchar(15) NOT NULL default '',
        public string Cpf { get; set; }//`cpf` varchar(20) NOT NULL default '',
        public DateTime? Emissao { get; set; }//`emissao` date NOT NULL default '0000-00-00',
        public DateTime? Vencimento { get; set; }//`vencimento` date NOT NULL default '0000-00-00',
        public int Servico { get; set; }//`servico` tinyint(2) NOT NULL default '0',
        public DateTime? Baixado { get; set; }//`baixado` date NOT NULL default '0000-00-00',
        public int? Parcela { get; set; }//`parcela` tinyint(2) default NULL,
        public int? CodigoRegistro { get; set; }//`codreg` int(10) default NULL,
        public string Anuidade1 { get; set; }//`anu_1` varchar(4) default NULL,
        public string Anuidade2 { get; set; }//`anu_2` varchar(4) default NULL,
        public string Anuidade3 { get; set; }//`anu_3` varchar(5) default NULL,
        public string Anuidade4 { get; set; }//`anu_4` varchar(4) default NULL,
        public string Anuidade5 { get; set; }//`anu_5` varchar(4) default NULL,
        public decimal Valor { get; set; }//`valor` decimal(10,2) NOT NULL default '0.00',
        public decimal Valor1 { get; set; }//`valor1` decimal(10,2) NOT NULL default '0.00',
        public decimal Valor2 { get; set; }//`valor2` decimal(10,2) NOT NULL default '0.00',
        public decimal Valor3 { get; set; }//`valor3` decimal(10,2) NOT NULL default '0.00',
        public decimal Valor4 { get; set; }//`valor4` decimal(10,2) NOT NULL default '0.00',
        public DateTime? DataPagamento { get; set; }//`data_pagamento` date default '0000-00-00',
        public decimal? ValorPago { get; set; }//`valor_pago` decimal(10,2) default '0.00',
        public string NossoNumero { get; set; }//`nosso_numero` varchar(18) default '',
        public int NumeroRetorno { get; set; }//`nretorno` int(10) NOT NULL default '0',

        public decimal ObterValor => Valor + Valor1 + Valor2 + Valor3 + Valor4;
        public string Anuidade
        {
            get
            {
                string str = Anuidade1;
                if (!string.IsNullOrWhiteSpace(Anuidade2))
                    str += " / " + Anuidade2;
                if (!string.IsNullOrWhiteSpace(Anuidade3))
                    str += " / " + Anuidade3;
                if (!string.IsNullOrWhiteSpace(Anuidade4))
                    str += " / " + Anuidade4;
                if (!string.IsNullOrWhiteSpace(Anuidade5))
                    str += " / " + Anuidade5;
                return str;
            }
        }
        public BoletoRetornoGaleraPoco Retorno { get; set; }

        //public int TipoConvenio { get; set; }//`tp_convenio` tinyint(2) NOT NULL default '0',
        //public string Sacado { get; set; }//`sacado` varchar(60) NOT NULL default '',
        //public string Banco { get; set; }//`banco` enum('0','1') NOT NULL default '0',
        //public int Servico1 { get; set; }//`servico1` tinyint(2) NOT NULL default '0',
        //public int Servico2 { get; set; }//`servico2` tinyint(2) NOT NULL default '0',
        //public int Servico3 { get; set; }//`servico3` tinyint(2) NOT NULL default '0',
        //public int Servico4 { get; set; }//`servico4` tinyint(2) NOT NULL default '0',
        //public int User { get; set; }//`user` int(10) NOT NULL default '0',
        //public string InstrucoesLinha1 { get; set; }//`instrucoes_linha1` varchar(150) NOT NULL,
        //public string InstrucoesLinha2 { get; set; }//`instrucoes_linha2` varchar(150) NOT NULL,
        //public string InstrucoesLinha3 { get; set; }//`instrucoes_linha3` varchar(150) NOT NULL,
        //public string InstrucoesLinha4 { get; set; }//`instrucoes_linha4` varchar(150) NOT NULL,
        //public string InstrucoesLinha5 { get; set; }//`instrucoes_linha5` varchar(150) NOT NULL,
        //public int Regulariza { get; set; }//`regulariza` enum('0','1','2','3','4','5','6','7') default '0',
        //public string NumeroDocumento { get; set; }//`nrdoc` varchar(20) default '',
        //public string GeradoEm { get; set; }//`geradoem` enum('CREA','Internet') default 'CREA',
        //public DateTime? DataEmissaoUsuario { get; set; }//`usuarioemitiu` datetime default NULL,
        //public int? Termonr { get; set; }//`termonr` int(10) unsigned default NULL,
        //public string CodigoBarras { get; set; }//`codigo_barras` varchar(50) default '',
        //public string LinhaDigitavel { get; set; }//`linha_digitavel` varchar(60) default '',
        //public DateTime? DataPagamento { get; set; }//`data_pagamento` date default '0000-00-00',
        //public string Endereco { get; set; }//`endereco` varchar(80) default '',
        //public string Complemento { get; set; }//`complemento` varchar(30) default '',
        //public string Bairro { get; set; }//`bairro` varchar(50) default '',
        //public string Cep { get; set; }//`cep` varchar(8) default '',
        //public int? CodigoCidade { get; set; }//`codcidade` int(5) default '0',
        //public DateTime? DataCadastro { get; set; }//`data_cadastro` date default NULL,
    }
}
