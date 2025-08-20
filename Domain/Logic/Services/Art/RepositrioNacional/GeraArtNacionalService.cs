namespace Domain.Logic.Services.Art.RepositorioNacional
{
    using ConstantTypes.Art;
    using ConstantTypes.Art.RepositorioNacional;
    using Entities.Art;
    using Entities.Art.Poco.RepositorioNacional;
    using Entities.Art.Poco.RepositorioNacional.CargoFuncao;
    using Entities.Art.Poco.RepositorioNacional.MultiplaMensal;
    using Entities.Art.Poco.RepositorioNacional.ObraServico;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Service.Modules.Art.RepositorioNacional;
    using System.Collections.Generic;
    using System.Linq;

    public class GeraArtNacionalService : IGeraArtNacionalService
    {
        private readonly IArtRepository _artRepository;

        public GeraArtNacionalService(IArtRepository artRepository)
        {
            _artRepository = artRepository;
        }

        public List<object> GerarArtsParaTransmissao(ref List<Art> arts)
        {
            var artsNacional = new List<object>();
            arts.ForEach(art =>
            {
                if (art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO)
                {
                    artsNacional.Add(new ArtCargoFuncaoNacional(art));
                }
                else if (art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
                {
                    artsNacional.Add(new ArtObraServicoNacional(art));
                }
                else if (art.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
                {
                    artsNacional.Add(new ArtMultiplaMensalNacional(art));
                }

                art.AtualizaTransmissao((ArtNacional)artsNacional.Last());
            });

            return artsNacional;
        }

        public bool AtualizarTransmissao(List<Art> arts)
        {
            return _artRepository.AtualizarTodos(arts);
        }

        public List<ArtNacionalGerenciamento> GerarArtsParaGerenciamento(ref List<Art> arts)
        {
            var artsNacional = new List<ArtNacionalGerenciamento>();
            arts.ForEach(art =>
            {
                var gerenciamento = new ArtNacionalGerenciamento(art);
                artsNacional.Add(gerenciamento);
                art.AtualizaGerenciamentoTransmissao((EAcaoArtNacional)gerenciamento.acao);
            });

            return artsNacional;
        }
    }
}