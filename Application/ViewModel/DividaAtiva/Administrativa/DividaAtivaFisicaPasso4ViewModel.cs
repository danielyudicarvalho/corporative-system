namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Domain.Logic.Entities.Galera;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class DividaAtivaFisicaPasso4ViewModel : DividaAtivaAdmFisicaPassoViewModel
    {
        public DividaAtivaFisicaPasso4ViewModel()
        {
            CertidoesDividaAtivaSistemaLegado = new List<CDAGaleraPoco>();
        }

        [Display(Name = "Foi Gerada CDA?")]
        public bool FoiGeradaCDA { get; set; }

        [Display(Name = "Número:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(17, ErrorMessage = "o Número pode conter no máximo 17 caractéres.")]
        public string Numero { get; set; }

        [Display(Name = "Data Emissão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataEmissao { get; set; }

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? Valor { get; set; }

        public List<CDAGaleraPoco> CertidoesDividaAtivaSistemaLegado { get; set; }
    }
}