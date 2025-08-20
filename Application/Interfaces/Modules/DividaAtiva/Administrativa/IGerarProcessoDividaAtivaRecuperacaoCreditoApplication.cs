namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using Architecture;
    using Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    public interface IGerarProcessoDividaAtivaRecuperacaoCreditoApplication : IBaseApplication<DividaAtiva>
    {
        void Gerar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        GearProcessoDividaAtivaRCViewModel CalcularValorDevido(GearProcessoDividaAtivaRCViewModel viewModel);
    }
}
