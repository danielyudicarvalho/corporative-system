namespace Application.ViewModel.Tarefa
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Manutencao;
    using Domain.Logic.ConstantTypes;
    public class PesquisaTarefaViewModel : BaseViewModel
    {
        public bool PesquisaRedirecionada { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Número da Tarefa:")]
        public int? TarefaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaTarefa? SituacaoValorID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        public List<ResultadoConsultaTarefaViewModel> Tarefas { get; set; }
    }
}