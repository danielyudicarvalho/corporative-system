namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Processo.Administrativo;
    using Architecture;
    using System.Linq;

    public interface IProcessoAdmInteressadoRepository : IBaseRepositorio<ProcessoAdmInteressado>
    {
        IQueryable<ProcessoAdmInteressado> ObterInteressadosPorNome(string nome);
        IQueryable<ProcessoAdmInteressado> ObterInteressadosPorEmail(string email);
        ProcessoAdmInteressado ObterInteressadoPorCpfCnpj(string cpfCnpj);
    }
}