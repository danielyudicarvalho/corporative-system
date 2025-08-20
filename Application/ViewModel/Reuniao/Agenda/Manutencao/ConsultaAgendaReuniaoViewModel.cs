namespace Application.ViewModel.Reuniao.Agenda.Manutencao
{
    using System.Collections.Generic;
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class ConsultaAgendaReuniaoViewModel : BaseViewModel
    {
        [Display(Name = "Finalidade:")]
        public EFinalidadeReuniao? FinalidadeValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAgendaReuniao? SituacaoValorID { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "Exercício:")]
        [Range(2020, 9999, ErrorMessage = "Informe um exercício válido!")]
        public int? Exercicio { get; set; }

        [Display(Name = "Data de início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de término:")]
        public DateTime? DataFim { get; set; }

        public List<ResultadoConsultaAgendaReuniaoViewModel> Agendas { get; set; } = new List<ResultadoConsultaAgendaReuniaoViewModel>();
    }
}
