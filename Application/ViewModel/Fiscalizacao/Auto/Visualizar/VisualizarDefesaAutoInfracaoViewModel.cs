namespace Application.ViewModel.Fiscalizacao.Auto.Visualizar
{
    using System.Collections.Generic;
    public class VisualizarDefesaAutoInfracaoViewModel
    {
        public int DefesaAutoInfracaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public int DefesaRecursoID { get; set; }

        
        //public virtual DefesaRecurso DefesaRecurso { get; set; }

        public List<VisualizarHistoricoAutoInfracaoViewModel> HistoricoDefesas { get; set; }
    }
}
