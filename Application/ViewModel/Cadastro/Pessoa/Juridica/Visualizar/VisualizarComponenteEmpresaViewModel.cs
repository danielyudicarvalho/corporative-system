namespace Application.ViewModel.Cadastro.Pessoa.Juridica.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;

    public class VisualizarComponenteEmpresaViewModel
    {
        public string NomeComponente { get; set; }
        public string Tipo { get; set; }
        public string CpfCnpjComponente { get; set; }
        public EQualificacaoPJ? QualificacaoPJID { get; set; }
        public string Formacao { get; set; }
        public EGrauInstrucao? GrauInstrucaoValorID { get; set; }
        public long QuantidadeCotas { get; set; }
    }
}