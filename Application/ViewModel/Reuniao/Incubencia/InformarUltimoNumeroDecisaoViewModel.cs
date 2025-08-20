namespace Application.ViewModel.Reuniao.Incubencia
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class InformarUltimoNumeroDecisaoViewModel :BaseViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Último número utilizado em decisão:")]
        [Required(ErrorMessage = "Informe o número da última decisão gerada!")]
        [Range(0, 10000, ErrorMessage = "O número da decisão deve estar entre {1} e {2}")]
        public int? UltimoNumero { get; set; }

    }
}
