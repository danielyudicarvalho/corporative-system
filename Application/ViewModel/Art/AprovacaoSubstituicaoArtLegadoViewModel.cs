using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Art;

namespace Application.ViewModel.Art
{
    public class AprovacaoSubstituicaoArtLegadoViewModel : PesquisaArtViewModel
    {
        [Display(Name = "Nº ART Substituída:")]
        public string NumeroArtSubstituida { get; set; }

        [Display(Name = "Nº ART Substituta:")]
        public string NumeroArtSubstituta { get; set; }

        [Display(Name = "Decisão:")/*, Required(ErrorMessage = "Campo Obrigatório!")*/]        
        public ESituacaoAnaliseSubstituicaoART? ESituacaoAprovacaoSubstituicaoARTLegado { get; set; }

        [Display(Name = "Motivo do Indeferimento:")]
        //[StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        //[Required(ErrorMessage = "Campo Obrigatório!")]
        public string MotivoIndeferimentoSubstituicao { get; set; }        
    }
}