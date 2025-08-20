namespace Application.ViewModel.DividaAtiva.Executiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarDividaAtivaCobrancaExecucaoFiscalMovimentoViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalMovimentoID { get; set; }
        public EAcaoDividaAtivaCobrancaExecucaoFiscal AcaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public string Usuario { get; set; }
        public DateTime DataCadastro { get; set; }
        public Guid? SumarioAnexoArquivoPeticaoID { get; set; }
        public bool PodeSerDetalhado { get; protected set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaExecutiva? SituacaoValorID { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Foro:")]
        public int? OrgaoJulgadorID { get; set; }
        public string OrgaoJulgadorDescricao { get; set; }

        [Display(Name = "Data da Petição Inicial:")]
        public DateTime? DataPeticao { get; set; }

        [Display(Name = "Data da Distribuição:")]
        public DateTime? DataDistribuicao { get; set; }

        [Display(Name = "Número do Processo:")]
        public string NumeroProcessoJudicial { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Data do Pagamento:")]
        public DateTime? DataPagamento { get; set; }

        [Display(Name = "Valor Pago:")]
        public decimal? ValorPago { get; set; }
    }
}