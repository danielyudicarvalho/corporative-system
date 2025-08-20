namespace Application.ViewModel.Cadastro.Pessoa.Simplificada
{
    using System.ComponentModel.DataAnnotations;

    public class PessoaSimplificadaPJViewModel : PessoaSimplificadaViewModel
    {
        [Display(Name = "Nome Fantasia:"), Required(ErrorMessage = "Informe o Nome Fantasia!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string NomeFantasia { get; set; }

        [Display(Name = "CNPJ:"), Required(ErrorMessage = "Informe o CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string Cnpj { get; set; }

        [Display(Name = "Razão Social:"), Required(ErrorMessage = "Informe a Razão Social!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string RazaoSocial { get; set; }
    }
}