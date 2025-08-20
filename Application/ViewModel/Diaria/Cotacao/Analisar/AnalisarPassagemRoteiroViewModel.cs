namespace Application.ViewModel.Diaria.Cotacao.Analisar
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AnalisarPassagemRoteiroViewModel
    {
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public int NumeroRoteiro { get; set; }
        public DateTime DataHoraInicioRoteiro { get; set; }
        public DateTime? DataPrevisaoVooRoteiro { get; set; }
        public string Roteiro { get; set; }
        public DateTime? DataPassagem => Data.HasValue && Hora.HasValue ? Data + Hora : null;

        [Display(Name = "Data da Passagem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? Data { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public TimeSpan? Hora { get; set; }

        [Display(Name = "Valor da Passagem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ValorPassagem { get; set; }
    }
}