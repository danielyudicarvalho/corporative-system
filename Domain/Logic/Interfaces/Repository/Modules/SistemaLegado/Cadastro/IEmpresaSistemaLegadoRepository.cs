namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Entities.Galera;
    using System.Linq;

    public interface IEmpresaSistemaLegadoRepository : IBaseRepositorio<EmpresaSistemaLegado>
    {
        IQueryable<EmpresaSistemaLegado> ObterEmpresasAtivasComVinculoNaTabelaAnuidade(int[] exercicios);
        EmpresaSistemaLegado ObterPorCnpj(string cnpj);
    }
}