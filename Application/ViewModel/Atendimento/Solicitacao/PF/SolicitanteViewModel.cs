namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using Base;
    using System.ComponentModel.DataAnnotations;

    public class SolicitanteViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Informe o cpf do solicitante."), Display(Name = "CPF:")]
        public string CpfCnpj { get; set; }
    }
}