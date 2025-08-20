namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;

    public class GrupoAcessoPerfil : Auditor
    {
        public GrupoAcessoPerfil() {  }

        public GrupoAcessoPerfil(int perfilID, GrupoAcesso grupoAcesso)
        {
            PerfilID = perfilID;
            GrupoAcesso = grupoAcesso;
            SituacaoValorID = ESituacao.ATIVO;
        }

        public int GrupoAcessoPerfilID { get; set; }
        public int PerfilID { get; set; }
        public int GrupoAcessoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public virtual GrupoAcesso GrupoAcesso { get; set; }
        public virtual Perfil Perfil { get; set; }

        public virtual ICollection<UsuarioGrupoAcessoPerfil> UsuarioGrupoAcessoPerfils { get; set; } = new List<UsuarioGrupoAcessoPerfil>();

        public void Cancelar(int usuarioID)
        {
            SituacaoValorID = ESituacao.CANCELADO;

            if (!UsuarioGrupoAcessoPerfils.Any()) return;

            foreach (var usuarioGrupoAcessoPerfil in UsuarioGrupoAcessoPerfils) usuarioGrupoAcessoPerfil.Cancelar(usuarioID);
        }
    }
}