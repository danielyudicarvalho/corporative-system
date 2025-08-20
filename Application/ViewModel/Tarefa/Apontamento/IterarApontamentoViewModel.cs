using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Application.ViewModel.Cadastro.Arquivo.Anexo;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Tarefa.Apontamento
{
    public class IterarApontamentoViewModel : BaseViewModel
    {
        public int TarefaID { get; set; }

        [Display(Name = "Prioridade:")]
        [Required(ErrorMessage = "Selecione uma prioridade.")]
        public EPrioridade PrioridadeValorID { get; set; }

        [Display(Name = "Previsão de Atendimento:")]
        public int? PrevisaoDeAtendimento { get; set; }

        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Selecione uma situação.")]
        public ESituacaoIteracaoApontamento SituacaoValorAcaoID { get; set; }

        [Display(Name = "Descrição:")]
        [Required(ErrorMessage = "Informe a descrição da atividade.")]
        public string Descricao { get; set; }

        [Display(Name = "Data:")]
        [Required(ErrorMessage = "Informe a data da atividade.")]
        public DateTime? DataApontamento { get; set; }

        [Display(Name = "Quantidade de Horas:")]
        [Required(ErrorMessage = "Informe a quantidade de horas utlizadas na atividade.")]
        public TimeSpan? HoraGastaApontamento { get; set; }

        public List<NovoAnexoViewModel> Anexos = new List<NovoAnexoViewModel>();

        public bool EncerrouTarefa { get; set; }

    }
}