namespace Application.ViewModel.Tarefa.Apontamento
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes;

    public class PesquisaApontamentoViewModel : BaseViewModel
    {
        public bool PesquisaRedirecionada { get; set; }

        [Display(Name = "Somente Minhas Ocorrências?")]
        public bool MinhasOcorrencias { get; set; }

        [Display(Name = "Ocorrências Atribuídas?")]
        public bool Atribuida { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Selecione uma área.")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área Filha:")]
        public int? AreaFilhaID { get; set; }
        public List<SelectListItem> AreasFilhas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data Início:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Número da Tarefa:")]
        public int? TarefaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoApontamento? SituacaoValorAcaoID { get; set; }

        public List<ResultadoPesquisaApontamentoViewModel> Apontamentos { get; set; } = new List<ResultadoPesquisaApontamentoViewModel>();
    }
}