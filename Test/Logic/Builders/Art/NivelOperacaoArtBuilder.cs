namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;

    internal class NivelOperacaoArtBuilder
    {
        private int _nivelOperacaoArtID;
        private string _descricao;
        private int? _galeraCodigo;
        private int? _codigoCONFEA;
        private ESituacaoNivelOperacaoArt _situacaoValorID;

        internal static NivelOperacaoArtBuilder CriarUmNovoNivelOperacaoArt()
        {
            return new NivelOperacaoArtBuilder();
        }

        internal NivelOperacaoArtBuilder ComNivelOperacaoArtID(int nivelOperacaoArtID)
        {
            _nivelOperacaoArtID = nivelOperacaoArtID;
            return this;
        }

        internal NivelOperacaoArtBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal NivelOperacaoArtBuilder ComGaleraCodigo(int galeraCodigo)
        {
            _galeraCodigo = galeraCodigo;
            return this;
        }

        internal NivelOperacaoArtBuilder ComCodigoCONFEA(int codigoCONFEA)
        {
            _codigoCONFEA = codigoCONFEA;
            return this;
        }

        internal NivelOperacaoArtBuilder ComSituacao(ESituacaoNivelOperacaoArt situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal NivelOperacaoArt Criar()
        {
            return new NivelOperacaoArt
            {
                CodigoCONFEA = _codigoCONFEA,
                Descricao = _descricao,
                GaleraCodigo = _galeraCodigo,
                NivelOperacaoArtID = _nivelOperacaoArtID,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}