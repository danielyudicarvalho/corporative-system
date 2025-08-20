namespace Test.Logic.Builders.Cadastro.Arquivo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;

    internal class SumarioAnexoBuilder
    {
        private int _sumarioAnexoID;
        private int? _anexoID;
        private Guid _arquivoID;
        private string _nomeArquivo;
        private string _nomeBanco;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private string _nomeTabela;
        private int _chavePrimariaTabela;
        private ESituacaoSumarioAnexo _situacaoValorID;
        private ETipoArmazenamentoArquivo _tipoArmazenamentoArquivoValorID;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private string _usuarioCadastro;
        private string _usuarioAtualizacao;

        internal static SumarioAnexoBuilder CriarUmNovoAnexo()
        {
            return new SumarioAnexoBuilder();
        }

        internal SumarioAnexoBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal SumarioAnexoBuilder ComAnexoID(int anexoID)
        {
            _anexoID = anexoID;
            return this;
        }

        internal SumarioAnexoBuilder ComNomeTabela(string nomeTabela)
        {
            _nomeTabela = nomeTabela;
            return this;
        }

        internal SumarioAnexoBuilder ComArquivoID(Guid arquivoID)
        {
            _arquivoID = arquivoID;
            return this;
        }

        internal SumarioAnexoBuilder ComNomeArquivo(string nomeArquivo)
        {
            _nomeArquivo = nomeArquivo;
            return this;
        }

        internal SumarioAnexoBuilder ComNomeBanco(string nomeBanco)
        {
            _nomeBanco = nomeBanco;
            return this;
        }

        internal SumarioAnexoBuilder ComChavePrimariaTabela(int chavePrimariaTabela)
        {
            _chavePrimariaTabela = chavePrimariaTabela;
            return this;
        }

        internal SumarioAnexoBuilder ComSituacao(ESituacaoSumarioAnexo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal SumarioAnexoBuilder ComTipoArmazenamento(ETipoArmazenamentoArquivo tipoArmazenamentoArquivoValorID)
        {
            _tipoArmazenamentoArquivoValorID = tipoArmazenamentoArquivoValorID;
            return this;
        }

        internal SumarioAnexoBuilder ComNomeUsuarioCadastro(string nome)
        {
            _usuarioCadastro = nome;
            return this;
        }

        internal SumarioAnexoBuilder ComUsuarioCadastroID(int id)
        {
            _usuarioCadastroID = id;
            return this;
        }

        internal SumarioAnexoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal SumarioAnexoBuilder ComNomeUsuarioAtualizacao(string nome)
        {
            _usuarioAtualizacao = nome;
            return this;
        }

        internal SumarioAnexoBuilder ComUsuarioAtualizacaoID(int id)
        {
            _usuarioAtualizacaoID = id;
            return this;
        }

        internal SumarioAnexoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        public SumarioAnexo Criar()
        {
            return new SumarioAnexo
            {
                SumarioAnexoID = _sumarioAnexoID,
                AnexoID = _anexoID,
                ArquivoID = _arquivoID,
                NomeArquivo = _nomeArquivo,
                NomeBanco = _nomeBanco,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                NomeTabela = _nomeTabela,
                ChavePrimariaTabela = _chavePrimariaTabela,
                SituacaoValorID = _situacaoValorID,
                TipoArmazenamentoArquivoValorID = _tipoArmazenamentoArquivoValorID,
                DataAtualizacao = _dataAtualizacao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastro = _usuarioCadastro,
                UsuarioAtualizacao = _usuarioAtualizacao
            };
        }
    }
}