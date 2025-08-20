namespace Application.ViewModel.Anuidade.Profissional.Visualizar
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarAnuidadeProfissionalParcelaViewModel
    {
        public int AnuidadeProfissionalParcelaID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int NumeroParcela { get; set; }
        public DateTime? DataEnvioRecebimento { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoEnvioRecebimento SituacaoEnvioRecebimentoValorID { get; set; }
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }
        public decimal? ValorBoleto { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal ValorPago { get; set; }
        public string NossoNumero { get; set; }
        public bool PodeRealizarBaixaManual { get; set; }

        public string SituacaoBaixa()
        {
            return !string.IsNullOrWhiteSpace(NossoNumero) ? $"{SituacaoBaixaValorID.Descricao()} <b>({NossoNumero})</b>" : SituacaoBaixaValorID.Descricao();
        }
    }
}