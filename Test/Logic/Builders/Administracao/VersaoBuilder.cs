namespace Test.Logic.Builders.Administracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;

    internal class VersaoBuilder
    {
        private int _versaoID;
        private ETipoVersao _tipoVersaoValorID;
        private string _nomeVersao;
        private string _descricao;
        private ESituacao _situacaoValorID;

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

        internal VersaoBuilder ComNome(string nomeVersao)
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

        internal Versao Criar()
        {
            return new Versao
            {
                VersaoID = _versaoID,
                Descricao = _descricao,
                NomeVersao = _nomeVersao,
                SituacaoValorID = _situacaoValorID,
                TipoVersaoValorID = _tipoVersaoValorID
            };
        }
    }
}