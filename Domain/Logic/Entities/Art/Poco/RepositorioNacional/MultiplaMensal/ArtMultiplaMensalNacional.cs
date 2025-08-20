namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.MultiplaMensal
{
    using System.Collections.Generic;
    using System.Linq;

    public class ArtMultiplaMensalNacional : ArtNacional
    {
        public ArtMultiplaMensalNacional(Art art) : base(art)
        {
            PreencherContratos(art);
            PreencherAtividadesTecnicas(art.AtividadesTecnicas);
        }

        public List<ArtMultiplaMensalNacionalContrato> contratos { get; set; }
        public List<ArtMultiplaMensalNacionalAtividadeTecnica> atividadestecnicas { get; set; }

        private void PreencherAtividadesTecnicas(IEnumerable<AtividadeTecnicaArt> atividadesTecnicasArt)
        {
            atividadestecnicas = new List<ArtMultiplaMensalNacionalAtividadeTecnica>(atividadesTecnicasArt.Select(at => new ArtMultiplaMensalNacionalAtividadeTecnica(at)));
        }

        private void PreencherContratos(Art art)
        {
            contratos = new List<ArtMultiplaMensalNacionalContrato>(art.Contratantes.Select(c =>new ArtMultiplaMensalNacionalContrato(c)));
        }
    }
}