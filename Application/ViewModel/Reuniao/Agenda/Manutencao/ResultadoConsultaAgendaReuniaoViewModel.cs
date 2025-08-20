namespace Application.ViewModel.Reuniao.Agenda.Manutencao
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;

    public class ResultadoConsultaAgendaReuniaoViewModel
    {
        public int AgendaReuniaoID { get; set; }

        [Display(Name = "Finalidade:")]
        public EFinalidadeReuniao FinalidadeValorID { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }
        public int? AreaID { get; set; }

        [Display(Name = "Tipo :")]
        public ETipoReuniao? TipoReuniaoValorID { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        [Display(Name = "Data de início:")]
        public DateTime DataHoraInicio { get; set; }

        [Display(Name = "Data de término:")]
        public DateTime DataHoraPrevisaoFim { get; set; }
        public ESituacaoAgendaReuniao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }


    }
}
