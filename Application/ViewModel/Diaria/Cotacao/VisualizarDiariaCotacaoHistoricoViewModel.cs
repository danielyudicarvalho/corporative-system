namespace Application.ViewModel.Diaria.Cotacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDiariaCotacaoHistoricoViewModel
    {
        public int DiariaCotacaoHistoricoID { get; set; }
        public EAcaoDiariaCotacao AcaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool HistoricoPodeSerDetalhado { get; protected set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaCotacao? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:")]
        public string Motivo { get; set; }
    }
}