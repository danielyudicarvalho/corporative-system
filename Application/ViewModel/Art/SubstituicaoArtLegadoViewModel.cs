namespace Application.ViewModel.Art
{
    using System.ComponentModel.DataAnnotations;
    using SistemaLegado;
    public class SubstituicaoArtLegadoViewModel : BaseArtViewModel
    {
        [Display(Name = "Número da ART:"), StringLength(30, ErrorMessage = "Máximo 30 caracteres!"), Required(ErrorMessage = "Informe o número da ART.")]
        public string NumeroArt { get; set; }
        public ArtLegadoViewModel ArtLegado { get; set; }
    }
}
