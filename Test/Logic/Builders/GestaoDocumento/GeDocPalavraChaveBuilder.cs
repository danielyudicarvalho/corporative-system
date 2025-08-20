namespace Test.Logic.Builders.GestaoDocumento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoDocumento;
    using System;
    using System.Collections.Generic;

    internal class GeDocPalavraChaveBuilder
    {
        private int _geDocPalavraChaveID;
        private string _descricao;
        private ESituacaoGeDocPalavraChave _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private readonly List<GeDocPalavra> _palavras = new List<GeDocPalavra>();

        internal static GeDocPalavraChaveBuilder CriarUmaNovaGeDocPalavraChave()
        {
            return new GeDocPalavraChaveBuilder();
        }

        internal GeDocPalavraChaveBuilder ComGeDocPalavraChaveID(int geDocPalavraChaveID)
        {
            _geDocPalavraChaveID = geDocPalavraChaveID;
            return this;
        }

        internal GeDocPalavraChaveBuilder ComDescricao(string palavraChave)
        {
            _descricao = palavraChave;
            return this;
        }

        internal GeDocPalavraChaveBuilder ComSituacao(ESituacaoGeDocPalavraChave situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GeDocPalavraChaveBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GeDocPalavraChaveBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal GeDocPalavraChaveBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal GeDocPalavraChaveBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal GeDocPalavraChaveBuilder AdicionarPalavra(GeDocPalavra palavra)
        {
            _palavras.Add(palavra);
            return this;
        }

        internal GeDocPalavraChave Criar()
        {
            return new GeDocPalavraChave
            {
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                GeDocPalavraChaveID = _geDocPalavraChaveID,
                Descricao = _descricao,
                Palavras = _palavras,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}