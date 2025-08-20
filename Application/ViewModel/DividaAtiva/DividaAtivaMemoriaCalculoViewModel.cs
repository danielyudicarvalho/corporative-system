namespace Application.ViewModel.DividaAtiva
{
    using System;
    using System.Web.Mvc;
    using System.ComponentModel.DataAnnotations;

    public class DividaAtivaMemoriaCalculoViewModel
    {
        public int DividaAtivaMemoriaCalculoID { get; set; }

        [Display(Name = "Valor Original:")]
        public decimal ValorOriginal { get; set; }

        [Display(Name = "Valor Atualizado:")]
        public decimal ValorAtualizado { get; set; }

        [AllowHtml, Display(Name = "Memória de Cálculo:")]
        public string Calculo { get; set; }

        public DateTime DataCadastro { get; set; }
    }
}
