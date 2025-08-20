namespace Application.ViewModel.RecuperacaoCredito.Passo2
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class RecuperacaoCreditoDividaAtivaPasso2ViewModel
    {
        public int RecuperacaoCreditoID { get; set; }
        public int RecuperacaoCreditoDividaAtivaID { get; set; }
        public decimal ValorTotalDevido { get; set; }

        [Display(Name = "Tipo do Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoProcessoDividaAtivaRecuperacaoCredito? TipoProcessoValorID { get; set; }

        [Display(Name = "Fase:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EFaseDividaAtiva? FaseValorID { get; set; }

        [Display(Name = "Tipo da Cobrança:")]
        public ETipoCobrancaDividaAtivaRecuperacaoCredito? TipoCobrancaValorID { get; set; }

        [Display(Name = "Número da CDA:"), StringLength(20, ErrorMessage = "O número da CDA deve possuir no máximo 20 caracteres!")]
        public string NumeroCDA { get; set; }

        [Display(Name = "Data de Emissão da CDA:")]
        public DateTime? DataEmissaoCDA { get; set; }

        [Display(Name = "Número do Processo:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(20, ErrorMessage = "O número do processo deve possuir no máximo 20 caracteres!")]
        public string NumeroProcesso { get; set; }

        [Display(Name = "Valor Inicial Devido:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorInicialDevido { get; set; }

        [Display(Name = "Valor Atualizado:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorAtualizado { get; set; }

        [Display(Name = "Valor de Juros de Mora:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? ValorJurosMora { get; set; }

        [Display(Name = "Observação:")]
        public string Observacao { get; set; }

        [Display(Name = "Número da Ação:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(20, ErrorMessage = "O número da ação deve possuir no máximo 20 caracteres!")]
        public string NumeroAcaoExecucaoFiscal { get; set; }

        [Display(Name = "Ano:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Ano { get; set; }

        [Display(Name = "Primeira Anuidade:")]
        public int? PrimeiraAnuidade { get; set; }

        [Display(Name = "Segunda Anuidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? SegundaAnuidade { get; set; }

        public string StyleDivCDA => FaseValorID != EFaseDividaAtiva.Executiva ? string.Empty : "style=display:none";
        public string StyleDivNumeroAcao => FaseValorID == EFaseDividaAtiva.Executiva ? string.Empty : "style=display:none";
    }
}