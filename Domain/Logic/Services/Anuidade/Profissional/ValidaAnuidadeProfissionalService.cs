namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Architecture;
    using Entities.Anuidade;
    using Interfaces.Repository.Modules.Anuidade.Profissional;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Service.Modules.Anuidade.Profissional;

    public class ValidaAnuidadeProfissionalService : BaseService<AnuidadeProfissional>, IValidaAnuidadeProfissionalService
    {
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;

        public ValidaAnuidadeProfissionalService(IAnuidadeProfissionalRepository repository, IProfissionalSistemaRepository profissionalSistemaRepository) : base(repository)
        {
            _profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public AnuidadeProfissional Validar(int profissionalID)
        {
            var anuidadeProfissional = new AnuidadeProfissional();
            var profissional = _profissionalSistemaRepository.ObterPorID(profissionalID);
            if (profissional == null)
            {
                anuidadeProfissional.AdicionarQuebraDeRegra("Profissional não encontrado!");
                return anuidadeProfissional;
            }

            profissional.EstaEmDiaComAnuidade();
            if (profissional.EhValido) return anuidadeProfissional;

            anuidadeProfissional.AdicionarQuebrasDeRegra(profissional.ObterMensagens());
            return anuidadeProfissional;
        }
    }
}