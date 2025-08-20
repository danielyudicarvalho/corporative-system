namespace Test.Logic.Builders.Art
{
    using Domain.Logic.Entities.Art;

    internal class ArtQuantidadeAtividadeContratanteBuilder
    {
        private int _atividadeTecnicaArtID;
        private int _contratanteArtID;
        private decimal _quantidade;
        private AtividadeTecnicaArt _atividadeTecnicaArt;
        private ContratanteArt _contratanteArt;

        internal static ArtQuantidadeAtividadeContratanteBuilder CriarUmaNovaArtQuantidadeAtividadeContratante()
        {
            return new ArtQuantidadeAtividadeContratanteBuilder();
        }

        internal ArtQuantidadeAtividadeContratanteBuilder ComAtividadeTecnicaArtID(int atividadeTecnicaArtID)
        {
            _atividadeTecnicaArtID = atividadeTecnicaArtID;
            return this;
        }

        internal ArtQuantidadeAtividadeContratanteBuilder ComAtividadeTecnicaArt(AtividadeTecnicaArt atividadeTecnicaArt)
        {
            _atividadeTecnicaArt = atividadeTecnicaArt;
            _atividadeTecnicaArtID = atividadeTecnicaArt.AtividadeTecnicaArtID;
            return this;
        }

        internal ArtQuantidadeAtividadeContratanteBuilder ComContratanteArtID(int contratanteArtID)
        {
            _contratanteArtID = contratanteArtID;
            return this;
        }

        internal ArtQuantidadeAtividadeContratanteBuilder ComContratanteArt(ContratanteArt contratanteArt)
        {
            _contratanteArt = contratanteArt;
            _contratanteArtID = contratanteArt.ContratanteArtID;
            return this;
        }

        internal ArtQuantidadeAtividadeContratanteBuilder ComQuantidade(decimal quantidade)
        {
            _quantidade = quantidade;
            return this;
        }

        internal ArtQuantidadeAtividadeContratante Criar()
        {
            return new ArtQuantidadeAtividadeContratante
            {
                ContratanteArt = _contratanteArt,
                ContratanteArtID = _contratanteArtID,
                AtividadeTecnicaArtID = _atividadeTecnicaArtID,
                Quantidade = _quantidade,
                AtividadeTecnicaArt = _atividadeTecnicaArt
            };
        }
    }
}