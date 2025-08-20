namespace Application.ViewModel.Cadastro.Feriado
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class InserirFeriadoAnoViewModel : BaseViewModel
    {
        [Display(Name = "Feriado:"), Required(ErrorMessage = "Campo obrigatório")]
        public int? NovoFeriadoID { get; set; }
        public List<SelectListItem> Feriados { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data:"), Required(ErrorMessage = "Campo obrigatório")]
        public DateTime? Data { get; set; }

        [Display(Name = "Justificativa:"), AllowHtml, StringLength(500, ErrorMessage = "A {0} deve possuir no máximo {1} caractres!")]
        public string Justificativa { get; set; }
    }
}