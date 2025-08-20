namespace Application.Interfaces.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using System.Linq;

    public interface IEmpresaSistemaLegadoApplication : IBaseApplication<EmpresaSistemaLegado>
    {
        IQueryable<EmpresaSistemaLegado> ObterEmpresasAtivasComVinculoNaTabelaAnuidade(int[] exercicios);
        EmpresaSistemaLegado ObterPorCnpj(string cnpj);
    }
}