namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Commons.Util;
    using ConstantTypes.Art.RepositorioNacional;

    public class ArtNacionalDeclaracao
    {
        public ArtNacionalDeclaracao(EDeclaracaoArtNacional declaracaoArtNacional)
        {
            codigo = (int)declaracaoArtNacional;
            descricao = declaracaoArtNacional.Descricao();
        }

        public int codigo { get; set; }
        public string descricao { get; set; }
    }
}