namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarDiariaSolicitacaoHistoricoViewModel
    {
        public int DiariaSolicitacaoHistoricoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public EAcaoDiariaSolicitacao AcaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public bool HistoricoPodeSerDetalhado { get; protected set; }
        public ETipoDiariaMotivo? MotivoRejeicaoValorID { get; set; }
        public int? DiariaAlcadaAprovacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaSolicitacao? SituacaoValorID { get; set; }

        [Display(Name = "Justificativa Correção/Rejeição:")]
        public string JustificativaRejeicaoCorrecao { get; set; }

        [Display(Name = "Motivo:")]
        public string Motivo { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }

        [Display(Name = "Nome do Beneficiário:")]
        public string Nome { get; set; }

        [Display(Name = "Tipo do Beneficiário:")]
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        [Display(Name = "Data Início Evento:")]
        public DateTime? DataInicioEvento { get; set; }

        [Display(Name = "Data Término Evento:")]
        public DateTime? DataFimEvento { get; set; }

        [Display(Name = "Valor Pago pelo CREA?")]
        public bool? ValorEventoPagoCrea { get; set; }

        [Display(Name = "Valor Evento:")]
        public decimal? ValorEvento { get; set; }

        public int? AgendaReuniaoID { get; set; }

        [Display(Name = "Objetivo:")]
        public string Objetivo { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Agenda Reunião:")]
        public string AgendaReuniao { get; set; }

        [Display(Name = "Alçada de Aprovação:")]
        public string AlcadaAprovacao { get; set; }
    }
}