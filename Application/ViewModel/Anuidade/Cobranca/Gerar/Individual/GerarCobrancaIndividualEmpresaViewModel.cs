namespace Application.ViewModel.Anuidade.Cobranca.Gerar.Individual
{
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class GerarCobrancaIndividualEmpresaViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "CNPJ:"), Required(ErrorMessage = "Informe o CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string Cnpj { get; set; }

        [Display(Name = "Nome Fantasia:"), Required(ErrorMessage = "Informe o Nome Fantasia!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:"), Required(ErrorMessage = "Informe a Razão Social!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Tipo Empresa:")]
        public ETipoEmpresaSistema? TipoEmpresaSistemaValorID { get; set; }

        public List<GerarCobrancaIndividualAnuidadeEmpresaViewModel> AnuidadesEmAberto { get; set; } = new List<GerarCobrancaIndividualAnuidadeEmpresaViewModel>();
    }
}