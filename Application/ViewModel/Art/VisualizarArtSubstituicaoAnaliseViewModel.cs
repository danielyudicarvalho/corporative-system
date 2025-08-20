namespace Application.ViewModel.Art
{
    using Base;
    using Domain.Logic.Entities.Art;

    public class VisualizarArtSubstituicaoAnaliseViewModel : BaseViewModel
    {
        public Art ArtOrigem { get; set; }
        public Art ArtSubstituta { get; set; }
        public bool ComparaCampos { get; set; }
    }
}