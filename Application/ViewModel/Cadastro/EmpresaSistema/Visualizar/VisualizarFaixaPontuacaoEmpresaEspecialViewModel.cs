namespace Application.ViewModel.Cadastro.EmpresaSistema.Visualizar
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;

    public class VisualizarFaixaPontuacaoEmpresaEspecialViewModel
    {
        public ETipoFaixaPontuacaoEmpresaEspecial TipoPontuacaoValorID { get; set; }
        public EGrauRisco? NivelPontuacaoValorID { get; set; }
        public int Ponto { get; set; }
    }
}