namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    internal class UsuarioHistoricoLoginBuilder
    {
        private int _usuarioHistoricoLoginID;
        private int _usuarioID;
        private int _grupoAcessoPerfilID;
        private DateTime _dataLogin;
        private string _ip;
        private Usuario _usuario;
        private GrupoAcessoPerfil _grupoAcessoPerfil;

        internal static UsuarioHistoricoLoginBuilder CriarUmNovoUsuarioHistoricoLogin()
        {
            return new UsuarioHistoricoLoginBuilder();
        }

        internal UsuarioHistoricoLoginBuilder ComUsuarioHistoricoLoginID(int usuarioHistoricoLoginID)
        {
            _usuarioHistoricoLoginID = usuarioHistoricoLoginID;
            _usuarioHistoricoLoginID = usuarioHistoricoLoginID;
            return this;
        }

        internal UsuarioHistoricoLoginBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal UsuarioHistoricoLoginBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal UsuarioHistoricoLoginBuilder ComGrupoAcessoPerfilID(int grupoAcessoPerfilID)
        {
            _grupoAcessoPerfilID = grupoAcessoPerfilID;
            return this;
        }

        internal UsuarioHistoricoLoginBuilder ComGrupoAcessoPerfil(GrupoAcessoPerfil grupoAcessoPerfil)
        {
            _grupoAcessoPerfil = grupoAcessoPerfil;
            _grupoAcessoPerfilID = _grupoAcessoPerfil.GrupoAcessoPerfilID;
            return this;
        }

        internal UsuarioHistoricoLoginBuilder ComDataLogin(DateTime dataLogin)
        {
            _dataLogin = dataLogin;
            return this;
        }

        internal UsuarioHistoricoLoginBuilder ComIp(string ip)
        {
            _ip = ip;
            return this;
        }

        internal UsuarioHistoricoLogin Criar()
        {
            return new UsuarioHistoricoLogin
            {
                UsuarioHistoricoLoginID = _usuarioHistoricoLoginID,
                DataLogin = _dataLogin,
                GrupoAcessoPerfilID = _grupoAcessoPerfilID,
                GrupoAcessoPerfil = _grupoAcessoPerfil,
                Ip = _ip,
                Usuario = _usuario,
                UsuarioID = _usuarioID
            };
        }
    }
}