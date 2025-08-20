using Core.Logic.Cadastro;

namespace Core.Logic.Art
{
    using ConstantTypes;
    using System;

    public class ObraServicoArtMultiplaMensal
    {
        public int ContratanteArtID { get; set; }
        public ETipoDocumento TipoDocumentoValorID { get; set; }
        public string NumeroDocumento { get; set; }
        public int? ConvenioID { get; set; }

        public decimal ValorContrato { get; set; }

        public decimal? ValorArtIndividual { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime PrevisaoTermino { get; set; }

        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }
        public string NumeroConvenio { get; set; }

        public virtual ContratanteArt ContratanteArt { get; set; }
        public virtual Convenio Convenio { get; set; }
    }
}
