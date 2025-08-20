namespace Application.ViewModel.Anuidade.Empresa.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Financeiro;
    using Financeiro.TitulosReceber;
    using System;
    using System.Collections.Generic;

    public class VisualizarAnuidadeEmpresaViewModel
    {
        public int EmpresaSistemaID { get; set; }
        public int AnuidadeEmpresaID { get; set; }
        public int Ano { get; set; }
        public int TituloID { get; set; }
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public bool EhParcelamento { get; set; }
        public int TotalParcelas { get; set; }
        public int TotalParcelasPagas { get; set; }
        public DateTime? DataPagamento { get; set; }
        public ESituacaoPagamento? SituacaoPagamentoValorID { get; set; }
        public string Origem { get; protected set; }
        public ETipoDescontoAnuidade? TipoDescontoValorID { get; set; }
        public int? QuantidadeDuodecimo { get; set; }
        public DateTime? DataSolicitacao { get; set; }
        public bool EhRenegociacao { get; set; }
        public decimal Saldo { get; set; }
        public decimal? SaldoGuias { get; set; }
        public bool EhDivida { get; set; }
        public bool PermiteGerarBoletoPorGuias { get; protected set; }
        public bool PermitePrescrever { get; protected set; }
        public bool PodeImprimir { get; protected set; }
        public bool PermiteGerarSegundaViaProporcionalInterrupcao { get; set; }
        public bool EstaNaDivida { get; set; }

        public int? DividaAtivaID { get; set; }

        public bool ExisteParcelamentoEmAtraso { get; set; }
        public string ValorAPagar()
        {
            return SaldoGuias.HasValue ? SaldoGuias.Value.ToString("C") : Saldo.ToString("C");
        }

        public FaixaCriterioCobrancaViewModel FaixaCriterioCobranca { get; set; }
        public TituloViewModel Titulo { get; set; }

        public List<VisualizarAnuidadeEmpresaParcelaViewModel> Parcelas { get; set; } = new List<VisualizarAnuidadeEmpresaParcelaViewModel>();
        
    }
}