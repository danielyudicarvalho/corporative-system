namespace Application.ViewModel.Cadastro.Calendario.Manutencao
{
    using Base;
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class ConsultaCalendarioViewModel : BaseViewModel
    {
        public int CalendarioID { get; set; }
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoCalendario? TipoCalendarioValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoCalendario? SituacaoValorID { get; set; }

        public IList<ResultadoConsultaCalendarioViewModel> Calendarios { get; set; } = new List<ResultadoConsultaCalendarioViewModel>();
    }
}
