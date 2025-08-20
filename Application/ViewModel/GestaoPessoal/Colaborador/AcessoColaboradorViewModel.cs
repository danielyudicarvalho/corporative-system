namespace Application.ViewModel.GestaoPessoal.Colaborador
{
    using Application.ViewModel.Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class AcessoColaboradorViewModel : BaseViewModel
    {
        public int ColaboradorID { get; set; }

        [Display(Name = "Data de início:")]
        [Required(ErrorMessage = "Informe a Data!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Hora de início:")]
        [Required(ErrorMessage = "Informe a Hora!")]
        public TimeSpan? HoraInicio { get; set; }
        
        public DateTime? DataHoraInicio => DataInicio.HasValue && HoraInicio.HasValue ? DataInicio + HoraInicio : null;
        public DateTime? DataHoraFim => DataInicio.HasValue && HoraFim.HasValue ? DataInicio + HoraFim : null;        

        [Display(Name = "Hora de término:")]
        [Required(ErrorMessage = "Informe a hora!")]
        public TimeSpan? HoraFim { get; set; }
    }
}
