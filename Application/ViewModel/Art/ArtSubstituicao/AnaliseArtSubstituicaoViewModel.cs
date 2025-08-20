namespace Application.ViewModel.Art.ArtSubstituicao
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes.Art;
    using Visualizar;

    public class AnaliseArtSubstituicaoViewModel : BaseViewModel
    {
        public AnaliseArtSubstituicaoViewModel()
        {
            MotivosIndeferimento = new List<int>();
            Motivos = new List<ArtMotivoIndeferimentoSubstituicaoViewModel>();
        }

        public int ArtSubstituicaoID { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ESituacaoAnaliseSubstituicaoART? SituacaoAnaliseValorID { get; set; }

        [Display(Name = "Motivos:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public List<int> MotivosIndeferimento { get; set; }

        public IEnumerable<ArtMotivoIndeferimentoSubstituicaoViewModel> Motivos { get; set; }

        public VisualizarArtViewModel Art { get; set; }
    }
}