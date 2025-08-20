using System.Collections.Generic;
using Core.Architecture;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Autenticacao
{
    public class GrupoAcessoPerfil : Auditor
    {
        public GrupoAcessoPerfil()
        {
            UsuarioGrupoAcessoPerfils = new List<UsuarioGrupoAcessoPerfil>();
        }

        public int GrupoAcessoPerfilID { get; set; }
        public int PerfilID { get; set; }
        public int GrupoAcessoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
         
        public virtual GrupoAcesso GrupoAcesso { get; set; }
        public virtual Perfil Perfil { get; set; }
        public virtual ICollection<UsuarioGrupoAcessoPerfil> UsuarioGrupoAcessoPerfils { get; set; }
    }
}
