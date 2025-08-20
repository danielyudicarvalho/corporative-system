namespace Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Cadastro
{
    using Entities.Galera;
    using Architecture;
    using System.Linq;

    public interface IEmpresaSistemaLegadoService : IBaseService<EmpresaSistemaLegado>
    {
        IQueryable<EmpresaSistemaLegado> ObterEmpresasAtivasComVinculoNaTabelaAnuidade(int[] exercicios);
    }
}