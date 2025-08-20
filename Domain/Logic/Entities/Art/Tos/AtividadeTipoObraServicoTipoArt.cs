namespace Domain.Logic.Entities.Art.Tos
{
    using Domain.Logic.ConstantTypes.Art;
    public class AtividadeTipoObraServicoTipoArt 
    {
        public int AtividadeArtID { get; set; }
        public int TipoObraServicoArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public virtual  AtividadeArt AtividadeArt { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArt { get; set; }
    }
}
