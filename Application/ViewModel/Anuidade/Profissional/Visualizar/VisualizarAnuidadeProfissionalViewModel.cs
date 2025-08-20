namespace Application.ViewModel.Anuidade.Profissional.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Financeiro.TitulosReceber;
    using System;
    using System.Collections.Generic;

    public class VisualizarAnuidadeProfissionalViewModel
    {
        public int AnuidadeProfissionalID { get; set; }
        public int? TituloID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int Ano { get; set; }
        public EConselhoRegional? CodigoCreaPagamento { get; set; }
        public ESituacaoEnvioRecebimento SituacaoEnvioRecebimentoValorID { get; set; }
        public ETipoCriterioCobrancaAnuidadeProfissional TipoCriterioCobrancaID { get; set; }
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public bool EhParcelamento { get; set; }
        public int TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public int? SolicitacaoBaixaAnuidadeID { get; set; }
        public DateTime? DataEnvioRecebimento { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public ESituacaoPagamento? SituacaoPagamentoValorID { get; set; }
        public ETipoDescontoAnuidade? TipoDescontoValorID { get; set; }
        public int TotalDeParcelasEnviadas { get; set; }
        public string Origem { get; protected set; }
        public bool PodeObterAnuidadeDoConfea { get; protected set; }
        public int? QuantidadeDuodecimo { get; set; }
        public DateTime? DataSolicitacao { get; set; }
        public bool EhRenegociacao { get; set; }
        public decimal Saldo { get; set; }
        public decimal? SaldoGuias { get; set; }
        public bool EhDivida { get; set; }
        public bool PermiteGerarBoletoPorGuias { get; protected set; }
        public bool PermiteGerarSegundaViaProporcionalInterrupcao { get; protected set; }
        public bool PermitePrescrever { get; protected set; }
        public bool PodeImprimir { get; protected set; }
        public bool EstaNaDivida { get; set; }
        public int? DividaAtivaID { get; set; }
        public bool ExisteParcelamentoEmAtraso { get; set; }
        
        public string ValorAPagar()
        {
            return SaldoGuias.HasValue ? SaldoGuias.Value.ToString("C") : Saldo.ToString("C");
        }

        public TituloViewModel Titulo { get; set; }
        public List<VisualizarAnuidadeProfissionalParcelaViewModel> Parcelas { get; set; } = new List<VisualizarAnuidadeProfissionalParcelaViewModel>();
    }
}