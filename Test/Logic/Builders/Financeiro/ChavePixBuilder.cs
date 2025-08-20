namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using System;

    internal class ChavePixBuilder
    {
        private int _chavePixID;
        private int _pessoaID;
        private string _chave;
        private ETipoChavePix _tipoValorID;
        private ESituacaoChavePix _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private Pessoa _pessoa;

        internal static ChavePixBuilder CriarUmaNovaChavePix()
        {
            return new ChavePixBuilder();
        }

        internal ChavePixBuilder ComChavePixID(int chavePixID)
        {
            _chavePixID = chavePixID;
            return this;
        }

        internal ChavePixBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ChavePixBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal ChavePixBuilder ComChave(string chave)
        {
            _chave = chave;
            return this;
        }

        internal ChavePixBuilder ComTipo(ETipoChavePix tipoValorID)
        {
            _tipoValorID = tipoValorID;
            return this;
        }

        internal ChavePixBuilder ComSituacao(ESituacaoChavePix situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ChavePixBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ChavePixBuilder ComUsuarioCadastro(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ChavePixBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ChavePixBuilder ComUsuarioAtualizacao(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ChavePix Criar()
        {
            return new ChavePix
            {
                Chave = _chave,
                SituacaoValorID = _situacaoValorID,
                TipoValorID = _tipoValorID,
                PessoaID = _pessoaID,
                ChavePixID = _chavePixID,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Pessoa = _pessoa,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}