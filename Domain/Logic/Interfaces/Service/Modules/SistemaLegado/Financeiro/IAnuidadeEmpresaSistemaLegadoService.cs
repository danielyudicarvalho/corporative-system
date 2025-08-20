namespace Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Financeiro
{
    using Entities.Galera.Financeiro;
    using Architecture;
    using System.Linq;

    public interface IAnuidadeEmpresaSistemaLegadoService : IBaseService<AnuidadeEmpresaGaleraPoco>
    {
        IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(string cnpj, int[] exercicios);
    }
}