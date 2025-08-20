namespace Data.Logic.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using System.Linq;

    public class AnuidadeEmpresaSistemaLegadoRepository : BaseRepositorio<AnuidadeEmpresaGaleraPoco, SistemaLegadoContext>, IAnuidadeEmpresaSistemaLegadoRepository
    {
        public IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpj(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();
            return ObterSomente(x => x.Empresa.CNPJ == cnpj);
        }

        public IQueryable<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(string cnpj, int[] exercicios)
        {
            cnpj = cnpj.RemoveMascara();
            return ObterSomente(x => x.Empresa.CNPJ == cnpj && exercicios.Contains(x.ExercicioAnuidade));
        }
    }
}