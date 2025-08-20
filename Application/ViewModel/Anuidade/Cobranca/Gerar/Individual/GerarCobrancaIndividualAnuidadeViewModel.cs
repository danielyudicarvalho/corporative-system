namespace Application.ViewModel.Anuidade.Cobranca.Gerar.Individual
{
    using Base;
    using System.ComponentModel.DataAnnotations;

    public class GerarCobrancaIndividualAnuidadeViewModel : BaseViewModel
    {
        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CpfCnpj { get; set; }

        public GerarCobrancaIndividualEmpresaViewModel EmpresaSistema { get; set; }
        public GerarCobrancaIndividualProfissionalViewModel ProfissionalSistema { get; set; }
    }
}