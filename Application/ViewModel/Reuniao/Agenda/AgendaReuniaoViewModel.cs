namespace Application.ViewModel.Reuniao.Agenda
{
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class AgendaReuniaoViewModel : BaseViewModel
    {
        public int AgendaReuniaoID { get; set; }

        [Display(Name = "Finalidade:")]
        [Required(ErrorMessage = "Informe a Finalidade!")]
        public EFinalidadeReuniao? FinalidadeValorID { get; set; }

        [Display(Name = "Área:")]
        [Required(ErrorMessage = "Informe a Área!")]
        public int? AreaID { get; set; }

        public string Area { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo :")]
        [Required(ErrorMessage = "Informe o Tipo!")]
        public ETipoReuniao? TipoReuniaoValorID { get; set; }

        [Display(Name = "Número:")]
        [Required(ErrorMessage = "Informe o Número!")]
        public string Numero { get; set; }

        [Display(Name = "Exercício:")]
        [Required(ErrorMessage = "Informe o Exercício!")]
        [Range(2020, 9999, ErrorMessage = "Informe um exercício válido!")]
        public int? Exercicio { get; set; } 

        [Display(Name = "Data de início:")]
        [Required(ErrorMessage = "Informe a Data!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Hora de início:")]
        [Required(ErrorMessage = "Informe a Hora!")]
        public TimeSpan? HoraInicio { get; set; }

        public DateTime? DataHoraPrevisaoFim => DataFim.HasValue && HoraFim.HasValue ? DataFim + HoraFim : null;
        public DateTime? DataHoraInicio => DataInicio.HasValue && HoraInicio.HasValue ? DataInicio + HoraInicio : null;


        [Display(Name = "Data de término:")]
        [Required(ErrorMessage = "Informe a Data!")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Hora de término:")]
        [Required(ErrorMessage = "Informe a hora!")]
        public TimeSpan? HoraFim { get; set; }

        public bool HabilitarTipoReuniao()
        {
            return FinalidadeValorID.HasValue &&
                   new[]
                        {
                         EFinalidadeReuniao.Plenária,
                         EFinalidadeReuniao.Câmara_especializada,
                         EFinalidadeReuniao.Comissão,
                         EFinalidadeReuniao.Diretoria

                        }.Contains(FinalidadeValorID.Value);

        }
    }
}
