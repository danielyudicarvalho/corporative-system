namespace Application.ViewModel.Tarefa.Apontamento
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class AutorizacaoApontamentoViewModel : BaseViewModel
    {
        public int TarefaID { get; set; }

        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Selecione uma situação.")]
        public ESituacaoAutorizacaoApontamento SituacaoValorAcaoID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
        
    }
}