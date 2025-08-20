namespace Core.Logic.Art
{
    public class ArtQuantidadeAtividadeContratante
    {
        public int AtividadeTecnicaArtID { get; set; }
        public int ContratanteArtID { get; set; }
        public decimal Quantidade { get; set; }

        public virtual AtividadeTecnicaArt AtividadeTecnicaArt { get; set; }
        public virtual ContratanteArt ContratanteArt { get; set; }
    }
}
