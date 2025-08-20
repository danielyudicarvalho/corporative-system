namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;

    internal class ArtMotivoIndeferimentoSubstituicaoBuilder
    {
        private int _artMotivoIndeferimentoSubstituicaoID;
        private string _descricao;
        private ESituacao _situacaoValorID;

        internal static ArtMotivoIndeferimentoSubstituicaoBuilder CriarUmNovoMotivoIndeferimentoSubstituicao()
        {
            return new ArtMotivoIndeferimentoSubstituicaoBuilder();
        }

        internal ArtMotivoIndeferimentoSubstituicaoBuilder ComArtMotivoIndeferimentoSubstituicaoID(int artMotivoIndeferimentoSubstituicaoID)
        {
            _artMotivoIndeferimentoSubstituicaoID = artMotivoIndeferimentoSubstituicaoID;
            return this;
        }

        internal ArtMotivoIndeferimentoSubstituicaoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ArtMotivoIndeferimentoSubstituicaoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ArtMotivoIndeferimentoSubstituicao Criar()
        {
            return new ArtMotivoIndeferimentoSubstituicao
            {
                ArtMotivoIndeferimentoSubstituicaoID = _artMotivoIndeferimentoSubstituicaoID,
                Descricao = _descricao,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}