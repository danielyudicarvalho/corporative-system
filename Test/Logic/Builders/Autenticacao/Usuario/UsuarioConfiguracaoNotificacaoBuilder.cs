namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;

    internal class UsuarioConfiguracaoNotificacaoBuilder
    {
        private int _usuarioConfiguracaoNotificacaoID;
        private int _usuarioID;
        private ETipoConfiguracaoNotificacao _tipoValorID;
        private bool _receberNotificacaoEmail;
        private bool _receberNotificacaoSistema;
        private DateTime _dataCadastro;
        private ESituacaoUsuarioConfiguracaoNotificacao _situacaoValorID;
        private Usuario _usuario;

        internal static UsuarioConfiguracaoNotificacaoBuilder CriarUmNovoUsuarioConfiguracaoNotificacao()
        {
            return new UsuarioConfiguracaoNotificacaoBuilder();
        }

        internal UsuarioConfiguracaoNotificacaoBuilder ComUsuarioConfiguracaoNotificacaoID(int usuarioConfiguracaoNotificacaoID)
        {
            _usuarioConfiguracaoNotificacaoID = usuarioConfiguracaoNotificacaoID;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder ComTipo(ETipoConfiguracaoNotificacao tipoValorID)
        {
            _tipoValorID = tipoValorID;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder RecebendoNotificacaoPorEmail()
        {
            _receberNotificacaoEmail = true;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder RecebendoNotificacaoPorSistema()
        {
            _receberNotificacaoSistema = true;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal UsuarioConfiguracaoNotificacaoBuilder ComSituacao(ESituacaoUsuarioConfiguracaoNotificacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal UsuarioConfiguracaoNotificacao Criar()
        {
            return new UsuarioConfiguracaoNotificacao
            {
                DataCadastro = _dataCadastro,
                ReceberNotificacaoEmail = _receberNotificacaoEmail,
                ReceberNotificacaoSistema = _receberNotificacaoSistema,
                SituacaoValorID = _situacaoValorID,
                TipoValorID = _tipoValorID,
                Usuario = _usuario,
                UsuarioID = _usuarioID,
                UsuarioConfiguracaoNotificacaoID = _usuarioConfiguracaoNotificacaoID
            };
        }
    }
}