using System;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.Avaliacao
{
    public class AvaliacaoViewModel 
    {
        public int AvaliacaoID { get; set; }

        [Display(Name = "Data Inicial:")]
        [Required(ErrorMessage = "Informe a Data Inicial!")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        [Required(ErrorMessage = "Informe a Data Final!")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Tipo:")]
        [Required(ErrorMessage = "Informe o Tipo!")]
        public ETipoAvaliacao? TipoAvaliacaoID { get; set; }

        [Display(Name = "Descrição:")]
        [Required(ErrorMessage = "Informe a Descrição!")]
        public string Descricao { get; set; }
    }
}
