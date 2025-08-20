namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarSolicitacaoBaixaAnuidadeParcelaViewModel
    {
        public int NumeroParcela { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }
    }
}