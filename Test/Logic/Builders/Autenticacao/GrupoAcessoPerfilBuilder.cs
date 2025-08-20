namespace Test.Logic.Builders.Autenticacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;

    internal class GrupoAcessoPerfilBuilder
    {
        private int _grupoAcessoPerfilID;
        private int _perfilID;
        private int _grupoAcessoID;
        private ESituacao _situacaoValorID;
        private GrupoAcesso _grupoAcesso;
        private Perfil _perfil;
        private readonly List<UsuarioGrupoAcessoPerfil> _usuarios = new List<UsuarioGrupoAcessoPerfil>();

        internal static GrupoAcessoPerfilBuilder CriarUmNovoGrupoAcessoPerfil()
        {
            return new GrupoAcessoPerfilBuilder();
        }

        internal GrupoAcessoPerfilBuilder ComGrupoAcessoPerfilID(int grupoAcessoPerfilID)
        {
            _grupoAcessoPerfilID = grupoAcessoPerfilID;
            return this;
        }

        internal GrupoAcessoPerfilBuilder ComPerfilID(int perfilID)
        {
            _perfilID = perfilID;
            return this;
        }

        internal GrupoAcessoPerfilBuilder ComPerfil(Perfil perfil)
        {
            _perfil = perfil;
            _perfilID = perfil.PerfilID;
            return this;
        }

        internal GrupoAcessoPerfilBuilder ComGrupoAcessoID(int grupoAcessoID)
        {
            _grupoAcessoID = grupoAcessoID;
            return this;
        }

        internal GrupoAcessoPerfilBuilder ComGrupoAcesso(GrupoAcesso grupoAcesso)
        {
            _grupoAcesso = grupoAcesso;
            _grupoAcessoID = grupoAcesso.GrupoAcessoID;
            return this;
        }

        internal GrupoAcessoPerfilBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GrupoAcessoPerfilBuilder AdicionarUsuarioGrupoAcessoPerfil(UsuarioGrupoAcessoPerfil usuarioGrupoAcessoPerfil)
        {
            _usuarios.Add(usuarioGrupoAcessoPerfil);
            return this;
        }

        internal GrupoAcessoPerfil Criar()
        {
            return new GrupoAcessoPerfil
            {
                GrupoAcesso = _grupoAcesso,
                GrupoAcessoID = _grupoAcessoID,
                GrupoAcessoPerfilID = _grupoAcessoPerfilID,
                Perfil = _perfil,
                PerfilID = _perfilID,
                SituacaoValorID = _situacaoValorID,
                UsuarioGrupoAcessoPerfils = _usuarios
            };
        }
    }
}