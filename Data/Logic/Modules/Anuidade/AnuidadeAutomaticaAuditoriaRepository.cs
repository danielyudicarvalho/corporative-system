using System;
using System.Collections.Generic;
using Commons.Log;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Interfaces.Repository.Modules.Anuidade;

namespace Data.Logic.Modules.Anuidade
{
    public class AnuidadeAutomaticaAuditoriaRepository : BaseRepositorio<AnuidadeAutomaticaAuditoria, ECreaContext>, IAnuidadeAutomaticaAuditoriaRepository
    {
        public bool InserirEmLote(IList<AnuidadeAutomaticaAuditoria> logs)
        {
            try
            {
                context.AnuidadeAutomaticaAuditorias.AddRange(logs);
                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }
    }
}