namespace Application.ViewModel.Cadastro.Pessoa.Simplificada.PF
{
    using System.ComponentModel.DataAnnotations;
    public class PessoaFisicaSimplificadaViewModel : PessoaSimplificadaViewModel
    {
        [Display(Name = "CPF:")]
        [Required(ErrorMessage = "Informe o CPF.")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Informe o Nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Cadastrar Usuário para pessoa?")]
        public bool GerarUsuario { get; set; }
        public bool PossuiUsuario { get; set; }
    }
}
