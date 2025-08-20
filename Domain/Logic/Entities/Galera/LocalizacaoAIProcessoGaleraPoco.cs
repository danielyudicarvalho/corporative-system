namespace Domain.Logic.Entities.Galera
{
    using System.Collections.Generic;

    public class LocalizacaoAIProcessoGaleraPoco
    {
        public int Codigo { get; set; }    //int(2) unsigned zerofill NOT NULL default '00',
        public string Descricao { get; set; } // varchar(40) default NULL,
        public string Sigla { get; set; }     // varchar(9) default NULL,
        public int CodigoTramite { get; set; }  // int(4) NOT NULL default '0',

        public virtual ICollection<AutoInfracaoProcessoGaleraPoco> NaisProcessos { get; set; }
    }
}
