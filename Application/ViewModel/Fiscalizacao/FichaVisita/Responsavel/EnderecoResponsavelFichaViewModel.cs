using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.FichaVisita.Responsavel
{
    public class EnderecoResponsavelFichaViewModel : EnderecoFiscalizacaoViewModel
    {
        public int ResponsavelFichaVisitaID { get; set; }

        [Display(Name = "Caixa Postal?")]
        public bool EhCaixaPostal { get; set; }

        [Display(Name = "Nº Caixa Postal:")]
        [StringLength(10, ErrorMessage = "Máximo 10 caracteres!")]
        [Required(ErrorMessage = "Informe o número da caixa postal!")]
        public override string CaixaPostal { get; set; }
    }
}
