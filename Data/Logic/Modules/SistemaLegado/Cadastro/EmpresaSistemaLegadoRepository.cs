namespace Data.Logic.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using System.Linq;

    public class EmpresaSistemaLegadoRepository : BaseRepositorio<EmpresaSistemaLegado, SistemaLegadoContext>, IEmpresaSistemaLegadoRepository
    {
        public IQueryable<EmpresaSistemaLegado> ObterEmpresasAtivasComVinculoNaTabelaAnuidade(int[] exercicios)
        {
            return ObterSomente(x => x.SituacaoPocoID == 1 && x.Anuidades.Any(a => exercicios.Contains(a.ExercicioAnuidade)));
        }

        public EmpresaSistemaLegado ObterPorCnpj(string cnpj)
        {
            return ObterUltimo(e => e.CNPJ == cnpj);
        }
    }
}