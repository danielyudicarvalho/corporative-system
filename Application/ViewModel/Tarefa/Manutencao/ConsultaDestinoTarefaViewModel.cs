using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Tarefa.Manutencao
{
    public class ConsultaDestinoTarefaViewModel : BaseViewModel
    {
        [Display(Name = "Data Início:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Número da Tarefa:")]
        public int? TarefaID { get; set; }

        [Display(Name = "Área Destino:")]
        public int? AreaDestinoID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área Filha Destino:")]
        public int? AreaFilhaDestinoID { get; set; }
        public List<SelectListItem> AreasFilhas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área Origem:")]
        public int? AreaOrigemID { get; set; }
        public List<SelectListItem> AreasOrigem { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaTarefa? SituacaoValorID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        public List<ResultadoConsultaTarefaViewModel> Tarefas { get; set; } = new List<ResultadoConsultaTarefaViewModel>();
    }
}