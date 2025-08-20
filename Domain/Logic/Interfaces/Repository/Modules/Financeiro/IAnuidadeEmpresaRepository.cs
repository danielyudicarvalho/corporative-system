namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Entities.Financeiro;
    using Architecture;

    public interface IAnuidadeEmpresaRepository : IBaseRepositorio<AnuidadeEmpresa>
    {
        bool ExisteAnuidadeAtivaGerada(int ano, int empresaSistemaID);
    }
}