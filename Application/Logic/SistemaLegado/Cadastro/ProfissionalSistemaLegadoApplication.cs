namespace Application.Logic.SistemaLegado.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using Interfaces.Modules.SistemaLegado.Cadastro;

    public class ProfissionalSistemaLegadoApplication : BaseApplication<ProfissionalSistemaLegado>, IProfissionalSistemaLegadoApplication
    {
        private readonly IProfissionalSistemaLegadoRepository _repository;

        public ProfissionalSistemaLegadoApplication(IProfissionalSistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public ProfissionalSistemaLegado ObterPorCpf(string cpf)
        {
            return _repository.ObterPorCpf(cpf.RemoveMascara());
        }
    }
}