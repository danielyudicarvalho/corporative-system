namespace Application.ViewModel.Cadastro.EmpresaSistema
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class EmpresaSimplificadaViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "CNPJ:"), Required(ErrorMessage = "Informe o CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string Cnpj { get; set; }

        [Display(Name = "Nome Fantasia:"), Required(ErrorMessage = "Informe o Nome Fantasia!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:"), Required(ErrorMessage = "Informe a Razão Social!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string RazaoSocial { get; set; }
        public string TipoEmpresaSistema { get; set; }
        public int? TipoEmpresaSistemaValorID { get; set; }
        public DateTime? DataValidadeVisto { get; set; }
        public EUFForaMS? UFRegistroOrigemID { get; set; }
        public string SituacaoAnuidade { get; set; }
        
    }
}