namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    internal class UsuarioGrupoAcessoPerfilBuilder
    {
        private int _usuarioID;
        private int _grupoAcessoPerfilID;
        private ESituacao _situacaoID;
        private GrupoAcessoPerfil _grupoAcessoPerfil;
        private Usuario _usuario;

        internal static UsuarioGrupoAcessoPerfilBuilder CriarUmNovoUsuarioGrupoAcessoPerfil()
        {
            return new UsuarioGrupoAcessoPerfilBuilder();
        }

        internal UsuarioGrupoAcessoPerfilBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal UsuarioGrupoAcessoPerfilBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal UsuarioGrupoAcessoPerfilBuilder ComGrupoAcessoPerfilID(int grupoAcessoPerfilID)
        {
            _grupoAcessoPerfilID = grupoAcessoPerfilID;
            return this;
        }

        internal UsuarioGrupoAcessoPerfilBuilder ComGrupoAcessoPerfil(GrupoAcessoPerfil grupoAcessoPerfil)
        {
            _grupoAcessoPerfil = grupoAcessoPerfil;
            _grupoAcessoPerfilID = grupoAcessoPerfil.GrupoAcessoPerfilID;
            return this;
        }

        internal UsuarioGrupoAcessoPerfilBuilder ComSituacao(ESituacao situacaoID)
        {
            _situacaoID = situacaoID;
            return this;
        }

        internal UsuarioGrupoAcessoPerfil Criar()
        {
            return new UsuarioGrupoAcessoPerfil
            {
                GrupoAcessoPerfil = _grupoAcessoPerfil,
                GrupoAcessoPerfilID = _grupoAcessoPerfilID,
                SituacaoID = _situacaoID,
                UsuarioID = _usuarioID,
                Usuario = _usuario
            };
        }
    }
}