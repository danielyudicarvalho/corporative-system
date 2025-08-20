namespace Application.Logic.Art.RepositorioNacional
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.Poco.RepositorioNacional;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Art.RepositorioNacional;
    using Interfaces.Modules.Art.RepositorioNacional;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class GeraArtNacionalApplication : IGeraArtNacionalApplication
    {
        private readonly IGeraArtNacionalService _service;
        private readonly IArtRepository _artRepository;

        public GeraArtNacionalApplication(IGeraArtNacionalService service, IArtRepository artRepository)
        {
            _service = service;
            _artRepository = artRepository;
        }

        public List<Art> ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt tipoArt, int quantidadeDeRegistros, DateTime? dataInicial, DateTime? dataFinal, string numeroArt)
        {
            return _artRepository.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(tipoArt, quantidadeDeRegistros, dataInicial, dataFinal, numeroArt).ToList();
        }

        public List<Art> ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(int quantidadeDeRegistros, string numeroArt)
        {
            return _artRepository.ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(quantidadeDeRegistros, numeroArt).ToList();
        }

        public List<object> GerarArtsParaTransmissao(ref List<Art> arts)
        {
            return _service.GerarArtsParaTransmissao(ref arts);
        }

        public bool AtualizarTransmissao(List<Art> arts)
        {
            return _service.AtualizarTransmissao(arts);
        }

        public List<ArtNacionalGerenciamento> GerarArtsParaGerenciamento(ref List<Art> arts)
        {
            return _service.GerarArtsParaGerenciamento(ref arts);
        }
    }
}