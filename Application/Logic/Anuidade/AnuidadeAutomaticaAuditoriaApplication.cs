using System.Collections.Generic;
using Application.Architecture;
using Application.Interfaces.Modules.Anuidade;
using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Interfaces.Repository.Modules.Anuidade;

namespace Application.Logic.Anuidade
{
    public class AnuidadeAutomaticaAuditoriaApplication : BaseApplication<AnuidadeAutomaticaAuditoria>, IAnuidadeAutomaticaAuditoriaApplication
    {
        private readonly IAnuidadeAutomaticaAuditoriaRepository _repository;

        public AnuidadeAutomaticaAuditoriaApplication(IAnuidadeAutomaticaAuditoriaRepository repository)
        {
            _repository = repository;
        }

        public bool InserirEmLote(IList<AnuidadeAutomaticaAuditoria> logs)
        {
            return _repository.InserirEmLote(logs);
        }
    }
}