namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class InformarDataPagamentoCartorioViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Data Pagamento em Cartório:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataPagamentoCartorio { get; set; }
    }
}