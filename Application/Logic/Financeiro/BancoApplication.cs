namespace Application.Logic.Financeiro
{
    using Application.Interfaces.Modules.Financeiro;
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using System.Collections.Generic;
    using System.Linq;

    public class BancoApplication : BaseApplication<Banco>, IBancoApplication
    {
        private readonly IBancoRepository _repository;

        public BancoApplication(IBancoRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Select2> ObterBancosAtivosSelect2Query(Select2Query param)
        {
            return _repository.ObterBancosAtivosSelect2Query(param).Select(b => new Select2(b.BancoID,b.ToString()));
        }
    }
}