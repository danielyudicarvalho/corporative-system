namespace Application.ViewModel.DividaAtiva.Executiva.MemoriaCalculoPagamento
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel
    {
        public DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel()
        {
            Codigo = Guid.NewGuid();
        }

        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public string DescricaoMotivo { get; set; }
        public Guid Codigo { get; set; }
        public ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID { get; set; }

        [Display(Name = "Valor do Desconto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorDesconto { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(500, ErrorMessage = "A justificativa deve possuir no máximo 500 caracteres!")]
        public string Justificativa { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
    }
}