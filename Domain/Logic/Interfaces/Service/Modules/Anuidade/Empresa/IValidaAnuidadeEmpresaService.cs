using Domain.Logic.Entities.Anuidade;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa
{
    public interface IValidaAnuidadeEmpresaService : IBaseService<AnuidadeEmpresa>
    {
        AnuidadeEmpresa Validar(int empresaSistemaID);
        AnuidadeEmpresa ValidarComQuadroTecnico(int empresaSistemaID);
    }
}