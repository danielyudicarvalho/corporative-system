namespace Data.Logic.Modules.Reuniao.Convocacao
{
    using System;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    public class ReuniaoConvocadoRepository : BaseRepositorio<ReuniaoConvocado, ECreaContext>, IReuniaoConvocadoRepository
    {
        public IQueryable<ReuniaoConvocado> ObterConvocadosPorNome(string nome)
        {
            return ObterSomente(x => x.Nome.Contains(nome)).Take(10).OrderBy(x => x.Nome);
        }

        public IQueryable<ReuniaoConvocado> ObterConvocadosPorEmail(string email)
        {
            return ObterSomente(x => x.Email.Contains(email)).Take(10).OrderBy(x => x.Email);
        }

        public ReuniaoConvocado ObterPorGuid(Guid id)
        {
            return Obter(x => x.Id == id);
        }
    }
}