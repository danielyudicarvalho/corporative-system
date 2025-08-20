namespace Core.Logic.Art
{
    public class AtividadeTecnicaArt
    {
        public int AtividadeTecnicaArtID { get; set; }
        public int ArtID { get; set; }
        public int AtividadeArtID { get; set; }

        public int? TipoObraServicoArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }
        
        public int UnidadeMedidaAtividadeArtID { get; set; }
        
        public decimal? Quantidade { get; set; }

        public virtual Art Art { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArt { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArtComplemento { get; set; }
        public virtual UnidadeAtividadeArt UnidadeMedidaAtividadeArt { get; set; }
        public virtual AtividadeArt AtividadeArt { get; set; }
    }
}
