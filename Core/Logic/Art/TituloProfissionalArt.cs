namespace Core.Logic.Art
{
    using Cadastro;

    public class TituloProfissionalArt
    {
        public int TituloProfissionalArtID { get; set; }
        public int ProfissionalTituloID { get; set; }
        public int ArtID { get; set; }

        public virtual ProfissionalTitulo ProfissionalTitulo { get; set; }
        public virtual Art Art { get; set; }
    }
}
