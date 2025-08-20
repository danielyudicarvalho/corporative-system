namespace Domain.Logic.Entities.Galera
{
    using System;

    public class ProfissionalEmpresaGaleraPoco
    {
        public int Sequencial { get; set; } //`sequencial` int(10) unsigned NOT NULL auto_increment,
        public int EmpresaID { get; set; } //`codigo` int(11) default NULL,
        public int RtQt { get; set; } //`rtqt` enum('1','2','9') default '1',
        public DateTime? DatAd { get; set; } //`dtad` date default NULL,
        public int ProfissionalID { get; set; } //`sqpr` int(11) default NULL,
        public string JtRa { get; set; } //`jtra` varchar(56) default NULL,
        public int Registro { get; set; } //`regi` int(1) default NULL,
        public decimal Remu { get; set; } //`remu` decimal(10,2) default NULL,
        public string CtRa { get; set; } //`ctra` varchar(12) default NULL,
        public string SeRi { get; set; } //`seri` varchar(5) default NULL,
        public int Inss { get; set; } //`inss` int(11) default NULL,
        public string Iss { get; set; } //`iss` varchar(13) default NULL,
        public DateTime? AtaCo { get; set; } //`dtco` date default NULL,
        public DateTime? DataBa { get; set; } //`dtba` date default NULL,
        public DateTime? DataCadastro { get; set; } //`data_cad` date default NULL,
        public string NumeroRegistroProfissional { get; set; } //`ncar` varchar(20) default NULL,
        public string NumeroRegistroEmpresa { get; set; } //`ncaremp` varchar(20) default NULL,
        public string ArtCargo { get; set; } //`art_cargo` varchar(20) default NULL,
        public DateTime? ExecepVence { get; set; } //`execep_vence` date default NULL,

        //public int partcap { get; set; } //`partcap` int(3) default NULL,
        //public DateTime? dtaprovrt { get; set; } //`dtaprovrt` date default NULL,
        //public string orgaprovrt { get; set; } //`orgaprovrt` char(2) default NULL,
        //public string qnths { get; set; } //`qnths` char(2) default NULL,
        //public string qntmin { get; set; } //`qntmin` char(2) default NULL,
        //public string periodo { get; set; } //`periodo` char(1) default NULL,
        //public string nulo { get; set; } //`nulo` char(0) default NULL,
        //public string dedicacao { get; set; } //`dedicacao` varchar(22) default NULL,
        //public string serveng { get; set; } //`serveng` char(1) default NULL,
        //PRIMARY KEY(`sequencial`),
        //KEY `codigo` (`codigo`),
        //KEY `sequencial` (`sequencial`),
        //KEY `sqpr` (`sqpr`),
        //KEY `ncar` (`ncar`),
        //KEY `ncaremp` (`ncaremp`)
        //ENGINE=MyISAM AUTO_INCREMENT = 22203 DEFAULT CHARSET = latin1 COMMENT='Vinculos entre Profissionais e Empresa';
    }
}
