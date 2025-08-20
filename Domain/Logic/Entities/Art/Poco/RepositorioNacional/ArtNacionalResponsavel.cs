namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    public class ArtNacionalResponsavel
    {
        public ArtNacionalResponsavel(Art art)
        {
            profissional = new ArtNacionalProfissional(art);

            if (art.EmpresaContratada != null || !string.IsNullOrWhiteSpace(art.RazaoSocialEmpresaContratada))
                empresa = new ArtNacionalEmpresa(art);
        }

        public ArtNacionalProfissional profissional { get; set; }
        public ArtNacionalEmpresa empresa { get; set; }
    }
}