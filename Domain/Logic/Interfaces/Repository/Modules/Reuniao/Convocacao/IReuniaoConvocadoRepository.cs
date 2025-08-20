namespace Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao
{
    using System;
    using System.Linq;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Architecture;
    public interface IReuniaoConvocadoRepository : IBaseRepositorio<ReuniaoConvocado>
    {
        IQueryable<ReuniaoConvocado> ObterConvocadosPorNome(string nome);
        IQueryable<ReuniaoConvocado> ObterConvocadosPorEmail(string email);
        ReuniaoConvocado ObterPorGuid(Guid id);
    }
}