namespace Domain.Logic.Interfaces.Service.Modules.Art.RepositorioNacional
{
    using Entities.Art;
    using Entities.Art.Poco.RepositorioNacional;
    using System.Collections.Generic;

    public interface IGeraArtNacionalService
    {
        List<object> GerarArtsParaTransmissao(ref List<Art> arts);
        bool AtualizarTransmissao(List<Art> arts);
        List<ArtNacionalGerenciamento> GerarArtsParaGerenciamento(ref List<Art> arts);
    }
}