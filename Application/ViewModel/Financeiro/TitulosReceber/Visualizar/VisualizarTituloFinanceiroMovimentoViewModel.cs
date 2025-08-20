namespace Application.ViewModel.Financeiro.TitulosReceber.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;

    public class VisualizarTituloFinanceiroMovimentoViewModel : BaseViewModel
    {
        public int TituloMovimentoID { get; set; }
        public int? GuiaID { get; set; }
        public string NumeroParcela { get; set; }
        public string Descricao { get; set; }
        public DateTime DataCredito { get; set; }
        public ESituacaoTituloMovimento SituacaoValorID { get; set; }
        public decimal Valor { get; set; }
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }
        public int? CreditoPlanoContasContabilID { get; set; }
        public int? DebitoPlanoContasContabilID { get; set; }
        public string CodigoContaContabilDebito { get; set; }
        public string CodigoContaContabilCredito { get; set; }
        public string NomeContaContabilDebito { get; set; }
        public string NomeContaContabilCredito { get; set; }
        public decimal ValorParticionadoCrea { get; set; }
        public ETipoMovimentoTitulo TipoMovimentoTituloValorID { get; set; }
        public string NaturezaFinanceira { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool PodeSerCancelado { get; protected set; }

    }
}