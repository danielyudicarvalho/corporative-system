namespace Test.Logic.Builders.GestaoDocumento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;

    internal class GeDocAcessoRapidoBuilder
    {
        private int _geDocAcessoRapidoID;
        private int _geDocID;
        private int _usuarioID;
        private ESituacaoGeDocAcessoRapido _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private GeDoc _documento;
        private Usuario _usuario;

        internal static GeDocAcessoRapidoBuilder CriarUmNovoGeDocAcessoRapido()
        {
            return new GeDocAcessoRapidoBuilder();
        }

        internal GeDocAcessoRapidoBuilder ComGeDocAcessoRapidoID(int geDocAcessoRapidoID)
        {
            _geDocAcessoRapidoID = geDocAcessoRapidoID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComGeDocID(int geDocID)
        {
            _geDocID = geDocID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComDocumento(GeDoc documento)
        {
            _documento = documento;
            _geDocID = documento.GeDocID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComSituacao(ESituacaoGeDocAcessoRapido situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal GeDocAcessoRapidoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal GeDocAcessoRapido Criar()
        {
            return new GeDocAcessoRapido
            {
                UsuarioID = _usuarioID,
                SituacaoValorID = _situacaoValorID,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Documento = _documento,
                GeDocAcessoRapidoID = _geDocAcessoRapidoID,
                GeDocID = _geDocID,
                Usuario = _usuario,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}