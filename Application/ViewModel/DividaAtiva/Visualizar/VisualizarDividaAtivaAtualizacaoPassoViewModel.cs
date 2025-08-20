namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class VisualizarDividaAtivaAtualizacaoPassoViewModel
    {
        public int DividaAtivaAtualizacaoPassoID { get; set; }
        public int DividaAtivaID { get; set; }
        public EPassoDividaAtiva PassoValorID { get; set; }
        public int UsuarioID { get; set; }
        public string NomeUsuario { get; set; }
        public DateTime Data { get; set; }
    }
}