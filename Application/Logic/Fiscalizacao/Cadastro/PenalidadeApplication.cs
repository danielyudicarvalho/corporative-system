namespace Application.Logic.Fiscalizacao.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.Fiscalizacao.Cadastro;
    using System.Collections.Generic;
    using ViewModel.Fiscalizacao.FichaVisita;

    public class PenalidadeApplication : BaseApplication<Penalidade>, IPenalidadeApplication
    {
        private readonly IPenalidadeRepository _repository;

        public PenalidadeApplication(IPenalidadeRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<PenalidadeViewModel> ObterAtivas()
        {
            return Mapper.Map<IEnumerable<PenalidadeViewModel>>(_repository.ObterAtivas());
        }
    }
}