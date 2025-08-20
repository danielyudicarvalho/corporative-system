namespace Data.Logic.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using System.Linq;

    public class AnuidadeProfissionalSistemaLegadoRepository : BaseRepositorio<AnuidadeProfissionalGaleraPoco, SistemaLegadoContext>, IAnuidadeProfissionalSistemaLegadoRepository
    {
        public IQueryable<AnuidadeProfissionalGaleraPoco> ObterAnuidadesPorCpf(string cpf)
        {
            cpf = cpf.RemoveMascara();
            return ObterSomente(x => x.Profissional.CPF == cpf);
        }
    }
}