namespace Application.ViewModel.Reuniao.Agenda.Visualizar
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    public class AgendaReuniaoHistoricoViewModel 
    {
        public int AgendaReuniaoHistoricoID { get; set; }
        public int AgendaReuniaoID { get; set; }

        [Display(Name = "Tipo :")]
        public ETipoReuniao? TipoReuniaoValorID { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; } 

        [Display(Name = "Data de início:")]
        [Required(ErrorMessage = "Informe a Data!")]
        public DateTime? DataHoraInicio { get; set; }

        [Display(Name = "Data de término:")]
        public DateTime? DataHoraPrevisaoFim { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAgendaReuniao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }

    }
}
