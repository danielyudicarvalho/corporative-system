namespace Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using Architecture;

    public interface IRecuperacaoCreditoCalendarioRepository : IBaseRepositorio<RecuperacaoCreditoCalendario>
    {
        RecuperacaoCreditoCalendario ObterCalendarioVigente();
        bool ExisteCalendarioVigente();
    }
}
