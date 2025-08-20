namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Collections.Generic;

    public class VisualizarDividaAtivaCobrancaCanceladaViewModel
    {
        public ETipoCobrancaDividaAtiva TipoCobrancaValorID { get; set; }
        public List<VisualizarDividaAtivaCobrancaViewModel> CobrancasCanceladas { get; set; } = new List<VisualizarDividaAtivaCobrancaViewModel>();
    }
}