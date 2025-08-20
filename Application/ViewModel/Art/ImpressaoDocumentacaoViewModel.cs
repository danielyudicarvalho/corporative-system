namespace Application.ViewModel.Art
{
    using System.Collections.Generic;
    using Visualizar;
    public class ImpressaoDocumentacaoViewModel : BaseArtViewModel
    {
        public IEnumerable<VisualizarContratanteArtViewModel>  Contratantes { get; set; }        
        public List<int> ContratanteArtIDs { get; set; }
        public int BoletoID { get; set; }
        public bool TemSaldo { get; set; }

        public string ObterContratantesIDsStr()
        {
            return ContratanteArtIDs != null ? string.Join(",", ContratanteArtIDs) : null;
        }
    }    
}