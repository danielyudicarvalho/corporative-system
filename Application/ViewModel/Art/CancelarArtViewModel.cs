namespace Application.ViewModel.Art
{
    using Domain.Logic.ConstantTypes.Art;
    using System.ComponentModel.DataAnnotations;

    public class CancelarArtViewModel : PesquisaArtViewModel
    {
        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EMotivosCancelamentoART? MotivoCancelamentoValorID { get; set; }
    }
}