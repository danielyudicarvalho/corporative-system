namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Base;
    using System.Collections.Generic;

    public class VisualizarDividaAtivaMemoriaCalculoViewModel : BaseViewModel
    {
        public List<DividaAtivaMemoriaCalculoViewModel> Memorias { get; set; } = new List<DividaAtivaMemoriaCalculoViewModel>();
    }
}