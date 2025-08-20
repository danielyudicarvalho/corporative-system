namespace Test.Logic.Builders.Cadastro.Arquivo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;

    internal class AnexoBuilder
    {
        private int _anexoID;
        private Guid _arquivoID;
        private string _nomeArquivo;
        private string _nomeTabela;
        private string _nomeBanco;
        private byte[] _arquivo;
        private byte[] _miniatura;
        private int _chavePrimariaTabela;
        private ESituacao _situacaoValorID;
        private SolicitacaoItem _solicitacaoItem;
        private AnexoProcesso _anexoProcesso;
        private SumarioAnexo _sumarioAnexo;

        internal static AnexoBuilder CriarUmNovoAnexo()
        {
            return new AnexoBuilder();
        }

        internal AnexoBuilder ComAnexoID(int anexoID)
        {
            _anexoID = anexoID;
            return this;
        }

        internal AnexoBuilder ComNomeTabela(string nomeTabela)
        {
            _nomeTabela = nomeTabela;
            return this;
        }

        internal AnexoBuilder ComArquivoID(Guid arquivoID)
        {
            _arquivoID = arquivoID;
            return this;
        }

        internal AnexoBuilder ComNomeArquivo(string nomeArquivo)
        {
            _nomeArquivo = nomeArquivo;
            return this;
        }

        internal AnexoBuilder ComNomeBanco(string nomeBanco)
        {
            _nomeBanco = nomeBanco;
            return this;
        }

        internal AnexoBuilder ComArquivo(byte[] arquivo)
        {
            _arquivo = arquivo;
            return this;
        }

        internal AnexoBuilder ComMiniatura(byte[] miniatura)
        {
            _miniatura = miniatura;
            return this;
        }

        internal AnexoBuilder ComChavePrimariaTabela(int chavePrimariaTabela)
        {
            _chavePrimariaTabela = chavePrimariaTabela;
            return this;
        }

        internal AnexoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AnexoBuilder ComSolicitacaoItem(SolicitacaoItem solicitacaoItem)
        {
            _solicitacaoItem = solicitacaoItem;
            return this;
        }

        internal AnexoBuilder ComAnexoProcesso(AnexoProcesso anexoProcesso)
        {
            _anexoProcesso = anexoProcesso;
            return this;
        }

        internal AnexoBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            return this;
        }

        internal Anexo Criar()
        {
            var anexo = new Anexo();
            anexo.AnexoID = _anexoID;
            anexo.AnexoProcesso = _anexoProcesso;
            anexo.Arquivo = _arquivo;
            anexo.ArquivoID = _arquivoID;
            anexo.ChavePrimariaTabela = _chavePrimariaTabela;
            anexo.Miniatura = _miniatura;
            anexo.NomeArquivo = _nomeArquivo;
            anexo.NomeBanco = _nomeBanco;
            anexo.NomeTabela = _nomeTabela;
            anexo.SituacaoValorID = _situacaoValorID;
            anexo.SolicitacaoItem = _solicitacaoItem;
            anexo.SumarioAnexo = _sumarioAnexo;
            return anexo;
        }
    }
}