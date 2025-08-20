namespace Test.Logic.Builders.GestaoDocumento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;

    internal class GeDocPalavraBuilder
    {
        private int _geDocPalavraID;
        private int _geDocPalavraChaveID;
        private int _geDocID;
        private bool _cancelada;
        private ESituacaoGeDocPalavra _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private GeDocPalavraChave _palavraChave;
        private GeDoc _documento;

        internal static GeDocPalavraBuilder CriarUmaNovaGeDocPalavra()
        {
            return new GeDocPalavraBuilder();
        }

        internal GeDocPalavraBuilder ComGeDocPalavraID(int geDocPalavraID)
        {
            _geDocPalavraID = geDocPalavraID;
            return this;
        }

        internal GeDocPalavraBuilder ComGeDocPalavraChaveID(int geDocPalavraChaveID)
        {
            _geDocPalavraChaveID = geDocPalavraChaveID;
            return this;
        }

        internal GeDocPalavraBuilder ComPalavraChave(GeDocPalavraChave palavraChave)
        {
            _palavraChave = palavraChave;
            _geDocPalavraChaveID = palavraChave.GeDocPalavraChaveID;
            return this;
        }

        internal GeDocPalavraBuilder ComGeDocID(int geDocID)
        {
            _geDocID = geDocID;
            return this;
        }

        internal GeDocPalavraBuilder ComDocumento(GeDoc documento)
        {
            _documento = documento;
            _geDocID = documento.GeDocID;
            return this;
        }

        internal GeDocPalavraBuilder EstandoCancelada()
        {
            _cancelada = true;
            return this;
        }

        internal GeDocPalavraBuilder ComSituacao(ESituacaoGeDocPalavra situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GeDocPalavraBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GeDocPalavraBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal GeDocPalavraBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal GeDocPalavraBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal GeDocPalavra Criar()
        {
            return new GeDocPalavra
            {
                PalavraChave = _palavraChave,
                Documento = _documento,
                Cancelada = _cancelada,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                GeDocID = _geDocID,
                GeDocPalavraChaveID = _geDocPalavraChaveID,
                GeDocPalavraID = _geDocPalavraID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}