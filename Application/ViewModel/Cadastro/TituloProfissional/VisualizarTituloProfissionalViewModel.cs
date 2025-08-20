namespace Application.ViewModel.Cadastro.TituloProfissional
{
    using Domain.Logic.ConstantTypes;

    public class VisualizarTituloProfissionalViewModel
    {
        public int TituloProfissionalID { get; set; }
        public string Codigo { get; set; }
        public string TituloMasculino { get; set; }
        public string TituloFeminino { get; set; }
        public string Abreviacao { get; set; }
        public EModalidadeCurso ModalidadeCursoValorID { get; set; }
        public ENivelFormacao NivelFormacaoID { get; set; }
        public EGrupoCurso GrupoCursoValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
    }
}