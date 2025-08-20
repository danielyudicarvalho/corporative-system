namespace Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Architecture;
    public interface IIndicadorDividaAtivaExecutivaAReceberService : IBaseService<IndicadorDividaAtivaExecutivaAReceber>
    {
        IndicadorDividaAtivaExecutivaAReceber Processar(UsuarioLogado usuarioLogado);
    }
}
