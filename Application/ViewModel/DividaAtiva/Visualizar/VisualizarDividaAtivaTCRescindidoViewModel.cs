namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDividaAtivaTCRescindidoViewModel
    {
        public int DividaAtivaID { get; set; }
        public int? RecuperacaoCreditoID { get; set; }

        [Display(Name = "Natureza:")]
        public ENaturezaTermoRescindido NaturezaTermoRescindidoValorID { get; set; }

        [Display(Name = "Nº do Termo:")]
        public string NumeroTermo { get; set; }

        [Display(Name = "Data Termo Inicial:")]
        public DateTime DataTermoInicial { get; set; }

        [Display(Name = "Data Prescrição:")]
        public DateTime DataPrescricao { get; set; }
        public int TotalParcelasOrigem { get; set; }

        [Display(Name = "Valor Original:")]
        public decimal ValorOriginal { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }

        public IList<VisualizarDividaAtivaParcelaRescindidaViewModel> ParcelasAtivas { get; set; } = new List<VisualizarDividaAtivaParcelaRescindidaViewModel>();
    }
}