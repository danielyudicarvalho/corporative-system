namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class EnviarProcessoParaProtestoViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Data Envio Protesto:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataEnvioProtesto { get; set; }
    }
}