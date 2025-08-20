namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro
{
    using Entities.Galera.Financeiro;
    using Architecture;
    using System.Linq;

    public interface IAnuidadeEmpresaSistemaLegadoRepository : IBaseRepositorio<AnuidadeEmpresaGaleraPoco>
    {
        IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(string cnpj, int[] exercicios);
        IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpj(string cnpj);
    }
}