namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations;

    public class AlterarSituacaoJulgamentoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public ESituacaoPenalidade? SituacaoAtualPenalidadeValorID { get; set; }
        public int? ProcessoMotivoAtualID { get; set; }
        public string DescricaoProcessoMotivoAtual { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoPenalidadeInformarJulgamentoOuDecisao? NovaSituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? NovoProcessoMotivoID { get; set; }
    }
}