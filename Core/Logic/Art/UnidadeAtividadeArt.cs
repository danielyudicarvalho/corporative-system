namespace Core.Logic.Art
{
    using Cadastro;
    using System.Collections.Generic;

    public partial class UnidadeAtividadeArt
    {
        public int UnidadeAtividadeArtID { get; set; }
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }

        public virtual ICollection<Valor> TiposArt { get; set; }
    }
}