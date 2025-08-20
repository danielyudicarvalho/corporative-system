namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AlterarSituacaoRelatoJulgamentoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public ESituacaoProcessoAIJulgamentoRelator? SituacaoAtualValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAIJulgamentoRelator? SituacaoRelatoValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoAlterarSituacaoID { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string JustificativaAlterarSituacao { get; set; }
    }
}