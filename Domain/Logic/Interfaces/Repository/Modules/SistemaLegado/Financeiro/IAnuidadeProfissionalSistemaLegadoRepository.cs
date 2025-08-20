namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Entities.Galera.Financeiro;
    using System.Linq;

    public interface IAnuidadeProfissionalSistemaLegadoRepository : IBaseRepositorio<AnuidadeProfissionalGaleraPoco>
    {
        IQueryable<AnuidadeProfissionalGaleraPoco> ObterAnuidadesPorCpf(string cpf);
    }
}