namespace Core.Logic.Galera
{
    public class AtividadeArtGaleraPoco
    {
        public long AtividadeArtID { get; set; } //int(10) unsigned NOT NULL auto_increment,
        public long ArtID { get; set; } //int(16) unsigned default '0',
        public int Nivel { get; set; } //int(3) unsigned zerofill default '000',
        public int Atividade { get; set; } //int(3) unsigned zerofill default '000',
        public string Codigo { get; set; } //varchar(5) default NULL,
        public decimal? Quantidade { get; set; } //decimal(12,4) default NULL,
        public int Unidade { get; set; } //int(3) unsigned default '0',
        public string GapAtividade2 { get; set; } //varchar(9) default NULL,
        public string GapNumeroArt { get; set; } //varchar(19) default NULL,

        public virtual ArtGaleraPoco Art { get; set; }
    }
}
