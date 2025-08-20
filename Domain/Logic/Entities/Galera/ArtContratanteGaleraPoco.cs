namespace Domain.Logic.Entities.Galera
{
    public class ArtContratanteGaleraPoco
    {
        public int Codigo { get; set; } //codigo` int(10) unsigned NOT NULL auto_increment,
        public int CodigoArt { get; set; }   //`codart` int(11) unsigned default NULL,
        public string Contratante { get; set; }   //`contratante` varchar(80) default NULL,
        public string CpfCnpj { get; set; }    //`cpfcnpj` varchar(14) default NULL,
        public string Endereco { get; set; }    //`endereco` varchar(80) default NULL,
        public string Bairro { get; set; }     //`bairro` varchar(60) default NULL,
        public string Cep { get; set; }     //`cep` varchar(8) default NULL,
        public int CodigoCiddade { get; set; }    //`codcidade` int(5) default NULL,
        public decimal ValorServico { get; set; }    //`valor_servico` decimal(13,2) default NULL,
        public decimal TaxaIndividual { get; set; }     //`taxa_individual` decimal(10,2) default NULL,

        public virtual ArtWebGaleraPoco Art { get; set; }
    }
}
