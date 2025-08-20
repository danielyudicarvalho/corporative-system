namespace Application.ViewModel.RecuperacaoCredito.Passo2
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class RecuperacaoCreditoParcelaTermoPasso2ViewModel : BaseViewModel
    {
        public int RecuperacaoCreditoID { get; set; }
        public ETipoDividaRecuperacaoCredito TipoDividaRecuperacaoCreditoValorID { get; set; }
        public int? ProcessoAIPenalidadeID { get; set; }
        public ESituacaoPenalidadeRecuperacaoCreditoProcessoAI? ProcessoAISituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Numero { get; set; }

        [Display(Name = "Data de Vencimento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataVencimento { get; set; }

        public decimal ValorParcela { get; set; }
        public decimal ValorAtualDevido { get; set; }
        public decimal ValorJurosMora { get; set; }
        public decimal ValorINPC { get; set; }
    }
}