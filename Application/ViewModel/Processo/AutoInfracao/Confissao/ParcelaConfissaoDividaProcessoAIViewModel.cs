namespace Application.ViewModel.Processo.AutoInfracao.Confissao
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    using System;

    public class ParcelaConfissaoDividaProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public int? Numero { get; set; }

        [Display(Name = "A parcela foi paga?")]
        public bool EstaPaga { get; set; }

        [Display(Name = "Valor:")]
        public decimal? Valor { get; set; }

        [Display(Name = "Nosso Número:")]
        public string NossoNumero { get; set; }

        [Display(Name = "Data de Vencimento:")]
        public DateTime? DataVencimento { get; set; }
    }
}