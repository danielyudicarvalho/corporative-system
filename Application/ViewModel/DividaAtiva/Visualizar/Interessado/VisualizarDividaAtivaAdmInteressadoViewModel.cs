namespace Application.ViewModel.DividaAtiva.Visualizar.Interessado
{
    using System;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Financeiro.Boleto;
    public class VisualizarDividaAtivaAdmInteressadoViewModel
    {
        public int DividaAtivaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
        public VisualizarBoletoViewModel Boleto { get; set; }

    }
}
