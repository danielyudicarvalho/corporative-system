using Application.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.GestaoPessoal.Colaborador
{
    public class AfastamentoColaboradorViewModel : BaseViewModel
    {
        public int ColaboradorAfastamentoID { get; set; }
        public int ColaboradorID { get; set; }

        [Display(Name = "Tipo Afastamento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? TipoAfastamentoColaboradorID { get; set; }
        public IList<SelectListItem> Tipos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de Previsão de Término:")]
        public DateTime? DataPrevisaoTermino { get; set; }
    }
}
