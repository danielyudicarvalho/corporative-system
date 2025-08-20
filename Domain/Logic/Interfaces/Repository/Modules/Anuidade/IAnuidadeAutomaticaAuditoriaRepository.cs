using System.Collections.Generic;
using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade
{
    public interface IAnuidadeAutomaticaAuditoriaRepository : IBaseRepositorio<AnuidadeAutomaticaAuditoria>
    {
        bool InserirEmLote(IList<AnuidadeAutomaticaAuditoria> logs);
    }
}