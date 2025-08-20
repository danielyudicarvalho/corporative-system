namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class VisualizarProcessoAIConfissaoDividaViewModel
    {
        public VisualizarProcessoAIConfissaoDividaViewModel()
        {
            Parcelas = new List<VisualizarProcessoAIConfissaoDividaParcelaViewModel>();
        }

        public int ProcessoAutoInfracaoID { get; set; }
        public int QuantidadeParcela { get; set; }
        public int TotalParcelaPaga { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataGeracao { get; set; }
        public DateTime? DataUltimoPagamento { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public ESituacaoProcessoAIConfissaoDivida SituacaoValorID { get; set; }

        public List<VisualizarProcessoAIConfissaoDividaParcelaViewModel> Parcelas { get; set; }

        public List<VisualizarProcessoAIConfissaoDividaParcelaViewModel> ParcelasAtivas => Parcelas.Where(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO).ToList();
    }
}