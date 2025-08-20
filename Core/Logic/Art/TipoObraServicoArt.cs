using System;
using System.Collections.Generic;
using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Administracao;

namespace Core.Logic.Art
{
    public class TipoObraServicoArt : Auditor
    {
        public TipoObraServicoArt()
        {
            TipoObraServicoArtFilhos = new List<TipoObraServicoArt>();
        }

        public int TipoObraServicoArtID { get; set; }
        public int GrupoArtID { get; set; }
        public string Descricao { get; set; }
        public int? TipoObraServicoArtPaiID { get; set; }


        public ESituacaoGrupoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public string NumeroDecisao { get; set; }
        public EAreaInstancia? AreaID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }




        public virtual  GrupoArt GrupoArt { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArtPai { get; set; }
        public virtual ICollection<TipoObraServicoArt> TipoObraServicoArtFilhos { get; set; }
    }
}
