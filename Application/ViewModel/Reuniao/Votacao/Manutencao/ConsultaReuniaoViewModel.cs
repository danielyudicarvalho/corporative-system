namespace Application.ViewModel.Reuniao.Votacao.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    public class ConsultaReuniaoViewModel : BaseViewModel
    {
        [Display(Name = "Finalidade:")]
        public EFinalidadeConsultaReuniao? FinalidadeValorID { get; set; }

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }

        [Display(Name = "Tipo :")]
        public ETipoReuniao? TipoReuniaoValorID { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        [Display(Name = "Data de Início:")]
        public DateTime? DataHoraInicio { get; set; }

        [Display(Name = "Data de Término:")]
        public DateTime? DataHoraFim { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniao? SituacaoValorID { get; set; }

        public IList<ResultadoConsultaReuniaoViewModel> Reunioes { get; set; } = new List<ResultadoConsultaReuniaoViewModel>();
    }
}
