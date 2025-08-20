namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class AtualizarSituacaoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public bool PossuiRecursoAtivoParaUltimoJulgamento { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EAtualizarSituacaoProcessoAutoInfracaoTela? SituacaoProcessoAIValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }
    }

    public enum EAtualizarSituacaoProcessoAutoInfracaoTela
    {
        ARQUIVADO = EAtualizarSituacaoProcessoAutoInfracao.ARQUIVADO,
        APRESENTAR_RECURSO = EAtualizarSituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = EAtualizarSituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
        PRESCRITO = EAtualizarSituacaoProcessoAutoInfracao.PRESCRITO,
        REANÁLISE = EAtualizarSituacaoProcessoAutoInfracao.REANÁLISE,
        NULIDADE = EAtualizarSituacaoProcessoAutoInfracao.NULIDADE,
        DILIGÊNCIA_RESPONDIDA = EAtualizarSituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA
    }
}