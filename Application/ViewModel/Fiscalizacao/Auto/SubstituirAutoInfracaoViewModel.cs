using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Fiscalizacao;

namespace Application.ViewModel.Fiscalizacao.Auto
{
    public class SubstituirAutoInfracaoViewModel
    {
        public int AutoInfracaoID { get; set; }

        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "E-mail:")]
        [StringLength(150, ErrorMessage = "Máximo 150 caracteres!")]
        [EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!")]
        public string Email { get; set; }

        [Display(Name = "Grau da multa:")]
        [Required(ErrorMessage = "Informe o Grau da multa!")]
        public EGrauMulta? GrauMulta { get; set; }

    }
}