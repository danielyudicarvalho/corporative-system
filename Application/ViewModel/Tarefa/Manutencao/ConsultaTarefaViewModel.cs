using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Tarefa.Manutencao
{
    public class ConsultaTarefaViewModel : BaseViewModel
    {
        [Display(Name = "Data início:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Número da tarefa:")]
        public int? TarefaID { get; set; }

        [Display(Name = "Área de destino:")]
        public int? AreaDestinoID { get; set; }
        public List<SelectListItem> AreasDestino { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área de origem:")]
        public int? AreaOrigemID { get; set; }
        public List<SelectListItem> AreasOrigem { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaTarefa? SituacaoValorID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
        public IList<ResultadoConsultaTarefaViewModel> Resultado { get; set; } = new List<ResultadoConsultaTarefaViewModel>();
    }
}