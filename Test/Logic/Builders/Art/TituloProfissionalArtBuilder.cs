namespace Test.Logic.Builders.Art
{
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;

    internal class TituloProfissionalArtBuilder
    {
        private int _tituloProfissionalArtID;
        private int _profissionalTituloID;
        private int _artID;
        private bool _excluir;
        private ProfissionalTitulo _profissionalTitulo;
        private Art _art;

        internal static TituloProfissionalArtBuilder CriarUmNovoTituloProfissionalArt()
        {
            return new TituloProfissionalArtBuilder();
        }

        internal TituloProfissionalArtBuilder ComTituloProfissionalArtID(int tituloProfissionalArtID)
        {
            _tituloProfissionalArtID = tituloProfissionalArtID;
            return this;
        }

        internal TituloProfissionalArtBuilder ComProfissionalTituloID(int profissionalTituloID)
        {
            _profissionalTituloID = profissionalTituloID;
            return this;
        }

        internal TituloProfissionalArtBuilder ComProfissionalTitulo(ProfissionalTitulo profissionalTitulo)
        {
            _profissionalTitulo = profissionalTitulo;
            _profissionalTituloID = profissionalTitulo.ProfissionalTituloID;
            return this;
        }

        internal TituloProfissionalArtBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal TituloProfissionalArtBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal TituloProfissionalArtBuilder SendoExcluido()
        {
            _excluir = true;
            return this;
        }

        internal TituloProfissionalArt Criar()
        {
            return new TituloProfissionalArt
            {
                Art = _art,
                ProfissionalTituloID = _profissionalTituloID,
                ArtID = _artID,
                Excluir = _excluir,
                ProfissionalTitulo = _profissionalTitulo,
                TituloProfissionalArtID = _tituloProfissionalArtID
            };
        }
    }
}