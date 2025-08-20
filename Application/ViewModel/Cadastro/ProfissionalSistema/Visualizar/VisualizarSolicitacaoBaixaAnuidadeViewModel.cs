namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;

    public class VisualizarSolicitacaoBaixaAnuidadeViewModel
    {
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public EConselhoRegional? ConselhoRegionalID { get; set; }
        public int? TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }

        public List<int> Anos { get; set; } = new List<int>();
        public List<VisualizarSolicitacaoBaixaAnuidadeParcelaViewModel> ParcelasValidas { get; set; } = new List<VisualizarSolicitacaoBaixaAnuidadeParcelaViewModel>();
    }
}