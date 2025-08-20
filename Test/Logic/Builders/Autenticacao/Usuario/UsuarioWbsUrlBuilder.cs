namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    internal class UsuarioWbsUrlBuilder
    {
        private int _usuarioWbsUrlID;
        private int _usuarioWbsID;
        private string _url;
        private ESituacao _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private UsuarioWbs _usuarioWbs;

        internal static UsuarioWbsUrlBuilder CriarUmNovoUsuarioWbsUrl()
        {
            return new UsuarioWbsUrlBuilder();
        }

        internal UsuarioWbsUrlBuilder ComUsuarioWbsUrlID(int usuarioWbsUrlID)
        {
            _usuarioWbsUrlID = usuarioWbsUrlID;
            return this;
        }

        internal UsuarioWbsUrlBuilder ComUsuarioWbsID(int usuarioWbsID)
        {
            _usuarioWbsID = usuarioWbsID;
            return this;
        }

        internal UsuarioWbsUrlBuilder ComUsuarioWbs(UsuarioWbs usuarioWbs)
        {
            _usuarioWbs = usuarioWbs;
            return this;
        }

        internal UsuarioWbsUrlBuilder ComUrl(string url)
        {
            _url = url;
            return this;
        }

        internal UsuarioWbsUrlBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal UsuarioWbsUrlBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }
        internal UsuarioWbsUrlBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal UsuarioWbsUrl Criar()
        {
            return new UsuarioWbsUrl
            {
                SituacaoValorID = _situacaoValorID,
                Url = _url,
                UsuarioWbs = _usuarioWbs,
                UsuarioWbsID = _usuarioWbsID,
                UsuarioWbsUrlID = _usuarioWbsUrlID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro
            };
        }
    }
}
