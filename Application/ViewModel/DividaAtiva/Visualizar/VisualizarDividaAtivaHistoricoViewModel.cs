namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;

    public class VisualizarDividaAtivaHistoricoViewModel
    {
        public int DividaAtivaHistoricoID { get; set; }
        public int DividaAtivaID { get; set; }
        public bool HistoricoPodeSerDetalhado { get; set; }
        public int? DividaAtivaCobrancaControlePagamentoID { get; set; }

        [Display(Name = "Ação:")]
        public EAcaoDividaAtiva AcaoValorID { get; set; }

        [Display(Name = "Fase:")]
        public EFaseDividaAtiva? FaseValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtiva? SituacaoValorID { get; set; }

        [Display(Name = "Situação Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Usuário Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Motivo:")]
        public string DescricaoProcessoMotivo { get; set; }

        [Display(Name = "Data Anterior do Termo Inicial:")]
        public DateTime? DataAnteriorTermoInicial { get; set; }

        [Display(Name = "Data Atual do Termo Inicial:")]
        public DateTime? DataTermoInicial { get; set; }

        [Display(Name = "Valor Anterior Original:")]
        public decimal? ValorAnteriorOriginal { get; set; }

        [Display(Name = "Valor Anterior Devido:")]
        public decimal? ValorAnteriorDevido { get; set; }

        [Display(Name = "Situação Anterior da Penalidade:")]
        public ESituacaoPenalidadeDividaAtiva? SituacaoAnteriorPenalidadeValorID { get; set; }

        [Display(Name = "Valor Atual Original:")]
        public decimal? ValorOriginal { get; set; }

        [Display(Name = "Valor Atual Devido:")]
        public decimal? ValorDevido { get; set; }

        [Display(Name = "Situação Atual Penalidade:")]
        public ESituacaoPenalidadeDividaAtiva? SituacaoPenalidadeValorID { get; set; }

        public VisualizarDividaAtivaCobrancaControlePagamentoViewModel ControlePagamento { get; set; }
    }
}