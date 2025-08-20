namespace Domain.Logic.Entities.Art
{
    public partial class ClassificacaoAtividadeArt
    {
        public int ClassificacaoAtividadeArtID { get; set; }
        public int GrupoClassificacaoAtividadeArtID { get; set; }        
        public string Descricao { get; set; }
        public string GaleraCodigo { get; set; }
        
        public virtual GrupoClassificacaoAtividadeArt GrupoClassificacaoAtividadeArt { get; set; }        
    }
}