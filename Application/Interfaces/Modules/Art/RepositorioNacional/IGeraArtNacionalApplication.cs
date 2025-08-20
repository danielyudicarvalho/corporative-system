namespace Application.Interfaces.Modules.Art.RepositorioNacional
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.Poco.RepositorioNacional;
    using System;
    using System.Collections.Generic;

    public interface IGeraArtNacionalApplication
    {
        List<Art> ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt tipoArt, int quantidadeDeRegistros, DateTime? dataInicial, DateTime? dataFinal, string numeroArt);
        List<Art> ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(int quantidadeDeRegistros, string numeroArt);
        List<object> GerarArtsParaTransmissao(ref List<Art> arts);
        bool AtualizarTransmissao(List<Art> arts);
        List<ArtNacionalGerenciamento> GerarArtsParaGerenciamento(ref List<Art> arts);
    }
}