namespace Application.ViewModel.Cadastro.RenovacaoTerco.Calendario
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class CalendarioRenovacaoTercoViewModel
    {
        public int CalendarioRenovacaoTercoID { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data Final:")]
        public DateTime? DataFim { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Exercício Quitação Anuidade:")]
        public int? ExercicioQuitacaoAnuidade { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data Limite Quitação Anuidade:")]
        public DateTime? DataLimiteQuitacaoAnuidade { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Tipo:")]
        public ETipoRenovacaoTerco? TipoOpcaoValorID { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data Início Mandato:")]
        public DateTime? DataInicioMandato { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data Final Mandato:")]
        public DateTime? DataFimMandato { get; set; }
    }
}