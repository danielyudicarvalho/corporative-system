namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class RelatarJulgamentoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public bool EnviandoParaJulgamento { get; set; }

        [Display(Name = "Fundamentação:"), AllowHtml]
        public string FundamentacaoInstrucaoTecnica { get; set; }

        [Display(Name = "Conclusão e Sugestão de Voto:"), AllowHtml]
        public string SugestaoVotoInstrucaoTecnica { get; set; }

        [Display(Name = "Justificativa:"), AllowHtml]
        public string JustificativaPenalidadeInstrucaoTecnica { get; set; }

        [Display(Name = "Situação da Penalidade:")]
        public ESituacaoPenalidadeComSituacaoRelato? SituacaoPenalidadeInstrucaoTecnicaValorID { get; set; }

        [Display(Name = "Motivo da Penalidade:")]
        public int? MotivoPenalidadeInstrucaoTecnicaID { get; set; }
        public string MotivoPenalidadeInstrucaoTecnica { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPenalidadeComSituacaoRelato? SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Motivo:")]
        public int? ProcessoMotivoID { get; set; }
        public IEnumerable<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Relatório Fundamentado:"), AllowHtml]
        public string Fundamentacao { get; set; }

        [Display(Name = "Voto:"), AllowHtml]
        public string Voto { get; set; }

        [Display(Name = "Justificativa:"), AllowHtml]
        public string Justificativa { get; set; }

        public bool SituacaoPenalidadeEhDeclararSeImpedidoOuDiligencia => new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(SituacaoPenalidadeValorID ?? 0);
        public string StyleDivProcessoMotivo => $"style=display:{(new[] { ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO, ESituacaoPenalidadeComSituacaoRelato.NULIDADE }.Contains(SituacaoPenalidadeValorID ?? 0) ? "block" : "none")};";
        public string StyleDivVoto => $"style=display:{(!SituacaoPenalidadeValorID.HasValue || !SituacaoPenalidadeEhDeclararSeImpedidoOuDiligencia ? "block" : "none")};";
        public string StyleDivJustificativa => $"style=display:{(SituacaoPenalidadeEhDeclararSeImpedidoOuDiligencia ? "block" : "none")};";
    }
}