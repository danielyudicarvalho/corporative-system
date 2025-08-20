namespace Application.Logic.DividaAtiva.Administrativa
{

    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito;
    using Application.Interfaces.Modules.DividaAtiva.Administrativa;
    public class GerarProcessoDividaAtivaRecuperacaoCreditoApplication : BaseApplication<DividaAtiva>, IGerarProcessoDividaAtivaRecuperacaoCreditoApplication
    {
        private readonly IGerarProcessoDividaAtivaRecuperacaoCreditoService service;

        public GerarProcessoDividaAtivaRecuperacaoCreditoApplication(IGerarProcessoDividaAtivaRecuperacaoCreditoService service)
        {
            this.service = service;
        }

        public void Gerar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Gerar(recuperacaoCreditoID, usuarioLogado);
        }

        public GearProcessoDividaAtivaRCViewModel CalcularValorDevido(GearProcessoDividaAtivaRCViewModel viewModel)
        {
            if (viewModel == null) return null;

            foreach (var parcela in viewModel.ParcelasEmAberto)
            {
                parcela.ValorCorrigido = service.ObterValorCorrigidoDaParcela(parcela.Valor, parcela.DataVencimento)
                    .ValorCorrigido;
            }

            return viewModel;
        }
    }
}