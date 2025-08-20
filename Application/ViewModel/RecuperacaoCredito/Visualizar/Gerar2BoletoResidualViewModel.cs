namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class Gerar2BoletoResidualViewModel : BaseViewModel
    {
        public int RecuperacaoCreditoAnuidadeID { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimentoBoleto { get; set; }
    }
}
