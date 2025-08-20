namespace Domain.Logic.Entities.Art
{
    using System.Collections.Generic;

    public partial class GrupoClassificacaoAtividadeArt
    {
        public int GrupoClassificacaoAtividadeArtID { get; set; }
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }

        public virtual ICollection<ClassificacaoAtividadeArt> Classificacoes { get; set; }
    }
}