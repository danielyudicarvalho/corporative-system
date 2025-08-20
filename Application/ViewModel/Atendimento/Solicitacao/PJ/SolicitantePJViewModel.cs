using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Atendimento.Solicitacao.PJ
{
    public class SolicitantePJViewModel : BaseViewModel
    {
        public int? PessoaID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Informe o CNPJ do solicitante."), Display(Name = "CNPJ:")]
        public string Cnpj { get; set; }
    }
}