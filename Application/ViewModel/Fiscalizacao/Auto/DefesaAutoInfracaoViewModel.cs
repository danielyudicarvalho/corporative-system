namespace Application.ViewModel.Fiscalizacao.Auto
{
    using DefesaRecurso;
    using Visualizar;
    public class DefesaAutoInfracaoViewModel
    {
        public int DefesaAutoInfracaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public int DefesaRecursoID { get; set; }
        public int? AutoInfracaoComplementacaoID { get; set; }
        public DefesaRecursoViewModel DefesaRecurso { get; set; }
        public VisualizarAutoInfracaoComplementacaoViewModel Complementacao { get; set; }
    }
}
