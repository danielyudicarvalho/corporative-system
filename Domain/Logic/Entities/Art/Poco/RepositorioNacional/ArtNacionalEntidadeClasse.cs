namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    public class ArtNacionalEntidadeClasse
    {
        public ArtNacionalEntidadeClasse(Art art)
        {
            codigo = art.EntidadeClasse.PessoaID;
            descricao = art.RazaoSocialEntidadeClasse;
        }

        public int codigo { get; set; }
        public string descricao { get; set; }
    }
}