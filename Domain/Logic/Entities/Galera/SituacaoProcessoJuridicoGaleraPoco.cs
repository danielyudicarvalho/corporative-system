namespace Domain.Logic.Entities.Galera
{
    using System.Collections.Generic;

    public class SituacaoProcessoJuridicoGaleraPoco
    {
        public SituacaoProcessoJuridicoGaleraPoco()
        {
            this.ProcessosJuridico = new List<ProcessoJuridicoGaleraPoco>();
        }

        public int Codigo { get; set; } //tinyint(3) unsigned NOT NULL auto_increment,
        public string Descricao { get; set; } //varchar(15) default NULL,

        public virtual ICollection<ProcessoJuridicoGaleraPoco> ProcessosJuridico { get; set; }
    }
}
