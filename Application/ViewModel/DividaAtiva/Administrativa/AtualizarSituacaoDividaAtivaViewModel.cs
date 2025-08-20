namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.ComponentModel.DataAnnotations;

    public class AtualizarSituacaoDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoAtualizarSituacaoDividaAtivaAnuidade? SituacaoValorIDAnuidade { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoAtualizarSituacaoDividaAtivaAutoInfracao? SituacaoValorIDAutoInfracao { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Justificativa { get; set; }
    }

    public enum ESituacaoAtualizarSituacaoDividaAtivaAnuidade
    {
        PRESCRITO = ESituacaoDividaAtiva.PRESCRITO,
        ARQUIVADO = ESituacaoDividaAtiva.ARQUIVADO,
        EXCLUÍDA = ESituacaoDividaAtiva.EXCLUÍDA
    }
    public enum ESituacaoAtualizarSituacaoDividaAtivaAutoInfracao
    {
        PRESCRITO = ESituacaoDividaAtiva.PRESCRITO,
        DEVOLVIDO_PELA_DÍVIDA_ATIVA = ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
        ARQUIVADO = ESituacaoDividaAtiva.ARQUIVADO,
        EXCLUÍDA = ESituacaoDividaAtiva.EXCLUÍDA
    }
}