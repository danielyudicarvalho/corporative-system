using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Autenticacao
{
    public class UsuarioGrupoAcessoPerfil
    {
        public int UsuarioID { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public ESituacao SituacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual GrupoAcessoPerfil GrupoAcessoPerfil { get; set; }
        public virtual Usuario Usuario { get; set; }
        
    }
}
