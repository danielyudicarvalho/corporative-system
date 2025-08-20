namespace Application.Logic.Administracao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao;
    using System.Collections.Generic;
    using ViewModel.Administracao;

    public class PainelControleWbsApplication : BaseApplication<PainelControleWbs>, IPainelControleWbsApplication
    {
        private readonly IPainelControleWbsRepository _repository;

        public PainelControleWbsApplication(IPainelControleWbsRepository repository)
        {
            _repository = repository;
        }

        public List<PainelControleWbsViewModel> ObterAtivos()
        {
            return Mapper.Map<List<PainelControleWbsViewModel>>(_repository.ObterAtivos());
        }
    }
}