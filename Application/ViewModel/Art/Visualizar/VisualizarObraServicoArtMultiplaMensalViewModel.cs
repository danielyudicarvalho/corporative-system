using System;
using Application.ViewModel.Cadastro.Convenio;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Art.Visualizar
{
    public class VisualizarObraServicoArtMultiplaMensalViewModel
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
        
        public  ConvenioViewModel Convenio { get; set; }
    }
}
