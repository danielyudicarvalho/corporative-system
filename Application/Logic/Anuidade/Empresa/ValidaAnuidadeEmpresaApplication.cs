namespace Application.Logic.Anuidade.Empresa
{
    using Architecture;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Modules.Anuidade.Empresa;

    public class ValidaAnuidadeEmpresaApplication : BaseApplication<AnuidadeEmpresa>, IValidaAnuidadeEmpresaApplication
    {
        private readonly IValidaAnuidadeEmpresaService _service;

        public ValidaAnuidadeEmpresaApplication(IValidaAnuidadeEmpresaService service)
        {
            _service = service;
        }

        public AnuidadeEmpresa Validar(int empresaSistemaID)
        {
            return _service.Validar(empresaSistemaID);
        }

        public AnuidadeEmpresa ValidarComQuadroTecnico(int empresaSistemaID)
        {
            return _service.ValidarComQuadroTecnico(empresaSistemaID);
        }
    }
}