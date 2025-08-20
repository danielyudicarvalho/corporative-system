namespace Application.ViewModel.Postagem.DiarioOficial.Visualizar
{
    using System;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarAIPublicacaoDiarioOficialViewModel
    {
        [Display(Name = "Nº AI")]
        public string NumeroProtocoloAI { get; set; }
        public int AutoInfracaoID { get; set; }
        public Guid Numero { get; set; }
    }
}
