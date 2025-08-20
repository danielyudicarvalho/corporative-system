namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Application.ViewModel.Art.Visualizar;

    [Serializable]
    public class NovaFichaArtViewModel
    {
        [Display(Name = "Nº ART:")]
        [Required(ErrorMessage = "Informe o número da ART!")]
        public string NumeroART { get; set; }
        public VisualizarArtViewModel  Art { get; set; }
    }
}