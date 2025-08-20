namespace Application.Interfaces.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Galera.Financeiro;
    using System.Linq;

    public interface IAnuidadeEmpresaSistemaLegadoApplication : IBaseApplication<AnuidadeEmpresaGaleraPoco>
    {
        IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(string cnpj, int[] exercicios);
    }
}