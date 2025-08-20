namespace Application.ViewModel.Cadastro.Restricao
{
    using System;
    using Base;
    using System.ComponentModel.DataAnnotations;
    public class FinalizarRestricaoViewModel : BaseViewModel
    {
        public VisualizarRestricaoViewModel Restricao { get; set; }
        public int RestricaoID { get; set; }

        [Display(Name = "Data de Final:")]
        [Required(ErrorMessage = "Informe a Data de Final da Restrição.")]
        public DateTime? DataFinalizar { get; set; }

    }
}
