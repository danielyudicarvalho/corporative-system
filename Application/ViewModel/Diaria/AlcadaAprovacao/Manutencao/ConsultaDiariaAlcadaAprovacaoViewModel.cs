namespace Application.ViewModel.Diaria.AlcadaAprovacao.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaDiariaAlcadaAprovacaoViewModel : BaseViewModel
    {
        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo de Participação:")]
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaAlcadaAprovacao? SituacaoValorID { get; set; }

        public List<ResultadoConsultaDiariaAlcadaAprovacaoViewModel> Alcadas { get; set; } = new List<ResultadoConsultaDiariaAlcadaAprovacaoViewModel>();
    }
}