namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.CargoFuncao
{
    using System.Linq;
    using System.Collections.Generic;

    public class ArtCargoFuncaoNacional : ArtNacional
    {
        public ArtCargoFuncaoNacional(Art art) : base(art)
        {
            contratos = ObterContratos(art.Contratantes.First());
            atividadestecnicas = ObterAtividades(art);
        }

        public List<ArtCargoFuncaoNacionalContrato> contratos { get; set; }
        public List<ArtCargoFuncaoNacionalAtividadeTecnica> atividadestecnicas { get; set; }

        public List<ArtCargoFuncaoNacionalContrato> ObterContratos(ContratanteArt contratanteArt)
        {
            return new List<ArtCargoFuncaoNacionalContrato> {new ArtCargoFuncaoNacionalContrato(contratanteArt)};
        }

        public List<ArtCargoFuncaoNacionalAtividadeTecnica> ObterAtividades(Art art)
        {
            var atividadesTecnicas = new List<ArtCargoFuncaoNacionalAtividadeTecnica>();

            foreach (var atividadeTecnica in art.AtividadesTecnicas)
                atividadesTecnicas.Add(new ArtCargoFuncaoNacionalAtividadeTecnica(atividadeTecnica));

            return atividadesTecnicas;
        }
    }
}