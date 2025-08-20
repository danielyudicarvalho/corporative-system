using System.Collections.Generic;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Art;

namespace Core.Logic.Art
{
    public class AtividadeArt
    {
        public int AtividadeArtID { get; set; }        
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }
        public bool EhMultipla { get; set; }

        public EGrupoAtividadeArt? GrupoAtividadeArtID { get; set; }

        public virtual ICollection<Valor>  TiposArt { get; set; }

    }
}