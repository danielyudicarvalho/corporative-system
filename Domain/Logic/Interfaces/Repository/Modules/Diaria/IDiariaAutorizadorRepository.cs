namespace Domain.Logic.Interfaces.Repository.Modules.Diaria
{
    using Architecture;
    using Entities.Diaria;

    public interface IDiariaAutorizadorRepository : IBaseRepositorio<DiariaAutorizador>
    {
        DiariaAutorizador ObterUltimoAtivo();
    }
}