namespace Application.Logic.Anuidade.Profissional
{
    using Architecture;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using Interfaces.Modules.Anuidade.Profissional;

    public class ValidaAnuidadeProfissionalApplication : BaseApplication<AnuidadeProfissional>, IValidaAnuidadeProfissionalApplication
    {
        private readonly IValidaAnuidadeProfissionalService _service;

        public ValidaAnuidadeProfissionalApplication(IValidaAnuidadeProfissionalService service)
        {
            _service = service;
        }

        public AnuidadeProfissional Validar(int profissionalID)
        {
            return _service.Validar(profissionalID);
        }
    }
}