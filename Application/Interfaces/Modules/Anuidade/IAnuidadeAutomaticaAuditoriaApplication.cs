using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Domain.Logic.Entities.Anuidade;

namespace Application.Interfaces.Modules.Anuidade
{
    public interface IAnuidadeAutomaticaAuditoriaApplication : IBaseApplication<AnuidadeAutomaticaAuditoria>
    {
        bool InserirEmLote(IList<AnuidadeAutomaticaAuditoria> logs);
    }
}