namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Cadastro;
    using Cadastro.PF.Profissional;

    public class ArtNacionalProfissionalTitulo
    {
        public ArtNacionalProfissionalTitulo(ProfissionalTitulo titulo, bool ehPrincipal)
        {
            codigo = ObterCodigo(titulo.TituloProfissional);
            principal = ehPrincipal ? "S" : "N";
        }

        public int codigo { get; set; }
        public string principal { get; set; }

        private int ObterCodigo(TituloProfissional titulo)
        {
            return int.Parse(titulo.Codigo);
        }
    }
}