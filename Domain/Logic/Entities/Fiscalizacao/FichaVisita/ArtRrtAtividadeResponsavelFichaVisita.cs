namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Art;

    public class ArtRrtAtividadeResponsavelFichaVisita
    {
        public int ArtRrtAtividadeResponsavelFichaVisitaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public string NumeroArtRrt { get; set; }
        public int? ArtID { get; set; }

        public virtual Art Art { get; set; }
        public virtual AtividadeResponsavelFichaVisita AtividadeResponsavelFichaVisita { get; set; }
    }
}
