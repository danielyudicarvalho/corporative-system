namespace Application.ViewModel.Cadastro.RenovacaoTerco.Calendario
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class PesquisaCalendarioRenovacaoTercoViewModel : BaseViewModel
    {
        [Display(Name = "Exercício Quitação Anuidade:")]
        public int? ExercicioQuitacaoAnuidade { get; set; }
        public List<SelectListItem> Exercicios { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo:")]
        public ETipoRenovacaoTerco? TipoOpcaoValorID { get; set; }

        public List<CalendarioRenovacaoTerco> Calendarios { get; set; } = new List<CalendarioRenovacaoTerco>();
    }
}