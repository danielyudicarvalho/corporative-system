namespace Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    public interface IIndicadorDividaAtivaAdmAReceberService : IBaseService<IndicadorDividaAtivaAdmAReceber>
    {
        IndicadorDividaAtivaAdmAReceber Processar(UsuarioLogado usuarioLogado);
    }
}
