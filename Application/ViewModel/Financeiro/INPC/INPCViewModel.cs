using System;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Financeiro.INPC
{
    [Serializable]
    public class INPCViewModel
    {
        public int INPCID { get; set; }

        [Display(Name = "Mês Referência:")]
        [Required(ErrorMessage = "Informe o Mês Referência!")]
        public int? MesReferencia { get; set; }
        public EMes EMes { get; set; }

        [Display(Name = "Ano Referência:")]
        [Required(ErrorMessage = "Informe o Ano Referência!")]        
        public int? AnoReferencia { get; set; }

        [Display(Name = "Porcentagem:")]
        [Required(ErrorMessage = "Informe a Porcentagem!")]
        public decimal Porcentagem { get; set; }        
    }
}