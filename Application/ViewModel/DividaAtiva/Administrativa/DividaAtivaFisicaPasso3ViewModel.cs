namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class DividaAtivaFisicaPasso3ViewModel : DividaAtivaAdmFisicaPassoViewModel
    {
        [Display(Name = "Foi Gerada Carta de Cobrança?")]
        public bool FoiGeradaCartaCobranca { get; set; }

        [Display(Name = "Data Emissão da Carta:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataEmissao { get; set; }

        [Display(Name = "Data Vencimento da Carta:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataVencimento { get; set; }

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? Valor { get; set; }

        [Display(Name = "Número AR:"), MaxLength(16, ErrorMessage = "Máximo 13 caracteres!")]
        public string NumeroAR { get; set; }

        [Display(Name = "Data Recebimento AR:")]
        public DateTime? DataRecebimentoAR { get; set; }

        [Display(Name = "Data da Postagem do AR:")]
        public DateTime? DataPostagemAR { get; set; }
    }
}