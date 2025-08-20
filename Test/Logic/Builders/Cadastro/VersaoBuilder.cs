namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;

    internal class VersaoBuilder
    {
        private int _versaoID;
        private ETipoVersao _tipoVersaoValorID;
        private string _nomeVersao;
        private string _descricao;
        private ESituacao _situacaoValorID;
        private int? _sumarioAnexoID;
        private SumarioAnexo _sumarioAnexo;
        private Anexo _anexo;

        internal static VersaoBuilder CriarUmaNovaVersao()
        {
            return new VersaoBuilder();
        }

        internal VersaoBuilder ComVersaoID(int versaoID)
        {
            _versaoID = versaoID;
            return this;
        }

        internal VersaoBuilder ComTipoVersao(ETipoVersao tipoVersaoValorID)
        {
            _tipoVersaoValorID = tipoVersaoValorID;
            return this;
        }

        internal VersaoBuilder ComNomeVersao(string nomeVersao)
        {
            _nomeVersao = nomeVersao;
            return this;
        }

        internal VersaoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal VersaoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal VersaoBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal VersaoBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            _sumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            return this;
        }

        internal VersaoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal Versao Criar()
        {
            return new Versao
            {
                SituacaoValorID =_situacaoValorID,
                Descricao = _descricao,
                SumarioAnexoID = _sumarioAnexoID,
                Anexo = _anexo,
                NomeVersao = _nomeVersao,
                SumarioAnexo = _sumarioAnexo,
                TipoVersaoValorID = _tipoVersaoValorID,
                VersaoID = _versaoID
            };
        }
    }
}