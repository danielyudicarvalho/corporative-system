namespace Application.ViewModel.Administracao.PessoaArea
{
    using Base;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class PessoaAreaViewModel : BaseViewModel
    {
        public int PessoaAreaID { get; set; }
        public int PessoaID { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Informe a área.")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Informe o cargo.")]
        public int? CargoID { get; set; }
        public List<SelectListItem> Cargos { get; set; }

        [Display(Name = "Data de início:"), Required(ErrorMessage = "Informe a data de início.")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Data previsão de término:")]
        public DateTime? DataPrevisaoTermino { get; set; }
    }
}