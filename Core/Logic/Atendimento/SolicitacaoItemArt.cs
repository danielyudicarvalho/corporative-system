namespace Core.Logic.Atendimento
{
    using Art;

    public class SolicitacaoItemArt
    {
        public int SolicitacaoItemArtID { get; set; }
        public int SolicitacaoID { get; set; }
        public string NumeroArt { get; set; }
        public string TipoArt { get; set; }
        public string Contratante { get; set; }
        public int? ArtID { get; set; }

        public virtual Art Art { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
    }
}
