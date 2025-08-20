namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.ObraServico
{
    using Domain.Logic.ConstantTypes.Art;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Art.RepositorioNacional;
    public class ArtObraServicoNacional : ArtNacional
    {
        public ArtObraServicoNacional(Art art) : base(art)
        {
            PreencherVinculos(art);
            PreencherContratos(art.Contratantes);

            if (!art.ArtComplementarID.HasValue || art.AtividadesTecnicas.Any())
                PreencherAtividadesTecnicas(art.AtividadesTecnicas);
        }

        public List<ArtObraServicoNacionalContrato> contratos { get; set; }
        public List<ArtObraServicoNacionalAtividadeTecnica> atividadestecnicas { get; set; }

        private void PreencherAtividadesTecnicas(IEnumerable<AtividadeTecnicaArt> atividadesTecnicasArt)
        {
            atividadestecnicas = new List<ArtObraServicoNacionalAtividadeTecnica>(atividadesTecnicasArt.Select(at => new ArtObraServicoNacionalAtividadeTecnica(at)));
        }
        private void PreencherContratos(IEnumerable<ContratanteArt> contratantes)
        {
            contratos = new List<ArtObraServicoNacionalContrato>(contratantes.Select(ca => new ArtObraServicoNacionalContrato(ca)));
        }
        private void PreencherVinculos(Art art)
        {
            if (art.ArtVinculada != null)
            {
                if(art.TipoParticipacaoTecnicaValorID == ETipoParticipacaoTecnica.INDIVIDUAL)
                    AdicionarVinculo(new ArtNacionalVinculo(art, art.ArtVinculada.Numero));
                else
                    AdicionarVinculo(new ArtNacionalVinculo(art.ArtVinculada));
            }

            if(art.EhComplementar)
                AdicionarVinculo(new ArtNacionalVinculo(EVinculoArtNacional.Vícnulo_por_Forma_de_Registro,art.ArtComplementar.Numero));
        }
    }
}