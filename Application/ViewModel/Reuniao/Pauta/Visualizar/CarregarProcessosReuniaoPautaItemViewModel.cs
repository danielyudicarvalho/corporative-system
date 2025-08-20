namespace Application.ViewModel.Reuniao.Pauta.Visualizar
{
    using Base;
    using System.Collections.Generic;

    public class CarregarProcessosReuniaoPautaItemViewModel : BaseViewModel
    {
        public int ReuniaoPautaItemPaiID { get; set; }
        public int? MaiorOrdem { get; set; }
        public List<VisualizarReuniaoPautaItemViewModel> ItensFilhos { get; set; } = new List<VisualizarReuniaoPautaItemViewModel>();
    }
}