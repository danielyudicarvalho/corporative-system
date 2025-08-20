namespace Application.Interfaces.Modules.Indicador.DividaAtiva
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    public interface IIndicadorDividaAtivaExecutivaAReceberApplication : IBaseApplication<IndicadorDividaAtivaExecutivaAReceber>
    {
        string Processar(UsuarioLogado usuario);
    }
}
