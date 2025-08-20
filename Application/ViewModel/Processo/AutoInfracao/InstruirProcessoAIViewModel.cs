namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class InstruirProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public bool EnviandoParaRelato { get; set; }

        [Display(Name = "Fundamentação Técnica:"), AllowHtml]
        public string Fundamentacao { get; set; }

        [Display(Name = "Conclusão e Sugestão de Voto:"), AllowHtml]
        public string SugestaoVoto { get; set; }

        [Display(Name = "Situação da Instrução:")]
        public ESituacaoPenalidadeComSituacaoRelato? SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Motivo:")]
        public int? MotivoPenalidadeID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Justificativa:"), AllowHtml]
        public string JustificativaPenalidade { get; set; }

        public string StyleDivMotivo => new[] { ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO, ESituacaoPenalidadeComSituacaoRelato.NULIDADE }.Contains(SituacaoPenalidadeValorID ?? 0) ? string.Empty : "style=display:none";
        public string StyleDivJustificativa => new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(SituacaoPenalidadeValorID ?? 0) ? string.Empty : "style=display:none";
        public string StyleDivFundamentacaoSugestaoVoto => !new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(SituacaoPenalidadeValorID ?? 0) ? string.Empty : "style=display:none";
    }
}