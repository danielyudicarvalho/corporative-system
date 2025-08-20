namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using System.Collections.Generic;

    internal class ArtSubstituicaoBuilder
    {
        private int _artID;
        private Art _art;
        private ESituacaoAprovacaoSubstituicaoART _situacaoAnaliseValorID;
        private readonly List<ArtMotivoIndeferimentoSubstituicao> _motivos = new List<ArtMotivoIndeferimentoSubstituicao>();

        internal static ArtSubstituicaoBuilder CriarUmaNovaArtSubstituicao()
        {
            return new ArtSubstituicaoBuilder();
        }

        internal ArtSubstituicaoBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal ArtSubstituicaoBuilder ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART situacaoAnaliseValorID)
        {
            _situacaoAnaliseValorID = situacaoAnaliseValorID;
            return this;
        }

        internal ArtSubstituicaoBuilder AdicionarMotivo(ArtMotivoIndeferimentoSubstituicao artMotivoIndeferimentoSubstituicao)
        {
            _motivos.Add(artMotivoIndeferimentoSubstituicao);
            return this;
        }

        internal ArtSubstituicao Criar()
        {
            return new ArtSubstituicao
            {
                ArtSubstituicaoID = _artID,
                Art = _art,
                SituacaoAnaliseValorID = _situacaoAnaliseValorID,
                MotivosIndeferimento = _motivos
            };
        }
    }
}