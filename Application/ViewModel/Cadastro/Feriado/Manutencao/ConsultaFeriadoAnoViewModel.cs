namespace Application.ViewModel.Cadastro.Feriado.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaFeriadoAnoViewModel: BaseViewModel
    {
        [Display(Name = "Feriado:")]
        public int? FeriadoID { get; set; }
        public List<SelectListItem> Feriados { get; set; } = new List<SelectListItem>();

        [Display(Name = "Ano:")]
        public int? Ano { get; set; }
        public List<SelectListItem> Anos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Dia:")]
        public int? Dia { get; set; }
        public List<SelectListItem> Dias { get; set; } = new List<SelectListItem>();

        [Display(Name = "Mês:")]
        public int? Mes { get; set; }
        public List<SelectListItem> Meses { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação:")]
        public ESituacaoFeriadoAno? SituacaoValorID { get; set; }

        public List<ResultadoConsultaFeriadoAnoViewModel> FeriadosPontosFacultativos { get; set; } = new List<ResultadoConsultaFeriadoAnoViewModel>();
    }
}