namespace Application.ViewModel.Diaria.Solicitacao.Passo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class Passo2TipoParticipacaoViewModel : PassoSolicitacaoDiariaViewModel
    {
        [Display(Name = "Agenda:")]
        [Required(ErrorMessage = "Informe a agenda!")]
        public int? AgendaReuniaoID { get; set; }
        public IList<SelectListItem> Agendas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Custos ou taxa de inscrição pagos pelo CREA?")]
        public bool ValorEventoPagoCrea { get; set; }

        [Display(Name = "Custo, taxa de inscrição:")]
        [Required(ErrorMessage = "Informe o custo, taxa de inscrição!")]
        public decimal? ValorEvento { get; set; }

        [Display(Name = "Data de início:")]
        [Required(ErrorMessage = "Informe a Data!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Hora de início:")]
        [Required(ErrorMessage = "Informe a Hora!")]
        public TimeSpan? HoraInicio { get; set; }

        [Display(Name = "Data de término:")]
        [Required(ErrorMessage = "Informe a Data!")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Hora de término:")]
        [Required(ErrorMessage = "Informe a hora!")]
        public TimeSpan? HoraFim { get; set; }

        public DateTime? DataFimEvento => DataFim.HasValue && HoraFim.HasValue ? DataFim + HoraFim : null;
        public DateTime? DataInicioEvento => DataInicio.HasValue && HoraInicio.HasValue ? DataInicio + HoraInicio : null;
    }
}