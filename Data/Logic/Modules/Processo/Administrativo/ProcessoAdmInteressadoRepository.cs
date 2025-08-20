namespace Data.Logic.Modules.Processo.Administrativo
{
    using Commons.Util;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using System.Linq;

    public class ProcessoAdmInteressadoRepository : BaseRepositorio<ProcessoAdmInteressado, ECreaContext>, IProcessoAdmInteressadoRepository
    {
        public IQueryable<ProcessoAdmInteressado> ObterInteressadosPorNome(string nome)
        {
            return ObterSomente(x => x.Nome.ToLower().Contains(nome.ToLower())).Take(10).OrderBy(x => x.Nome);
        }

        public IQueryable<ProcessoAdmInteressado> ObterInteressadosPorEmail(string email)
        {
            return ObterSomente(x => x.Email.ToLower().Contains(email.ToLower())).Take(10).OrderBy(x => x.Email);
        }

        public ProcessoAdmInteressado ObterInteressadoPorCpfCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return ObterUltimo(x => x.CpfCnpj == cpfCnpj);
        }
    }
}