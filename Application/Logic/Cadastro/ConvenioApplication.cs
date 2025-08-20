namespace Application.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Modules.Cadastro;

    public class ConvenioApplication : BaseApplication<Convenio>, IConvenioApplication
    {
        private readonly IConvenioRepository _repository;

        public ConvenioApplication(IConvenioRepository repository)
        {
            _repository = repository;
        }

        public bool ExisteConvenioPorTipoENumero(ETipoAcaoInstitucional tipoAcaoInstitucional, string numero)
        {
            return _repository.ExisteConvenioPorTipoENumero(tipoAcaoInstitucional, numero);
        }
    }
}