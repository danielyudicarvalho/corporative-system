namespace Application.ViewModel.Processo.AutoInfracao
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class Gerar2ViaBoletoProcessoAIViewModel : BaseViewModel
    {
        public int BoletoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimentoBoleto { get; set; }
    }
}
