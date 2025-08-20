namespace Domain.Logic.Entities.Galera
{
    public class SituacaoResponsavelGaleraPoco
    {
        public int Codigo { get; set; }//`codigo` tinyint(3) unsigned NOT NULL auto_increment,
        public string Descricao { get; set; }//`descricao` varchar(30) default NULL,

        //public DateTime? DataCadastro { get; set; }//`data_cad` date default NULL,
        //public string TravaPortal { get; set; }//`trava_portal` enum('N','S') default 'N',
        //public string TravaRa { get; set; }//`trava_ra` enum('N','S') default 'N',
        //public string TravaArt { get; set; }//`trava_art` enum('N','S') default 'N',
    }
}
