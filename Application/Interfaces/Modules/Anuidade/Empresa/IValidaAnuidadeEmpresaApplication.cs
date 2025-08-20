namespace Application.Interfaces.Modules.Anuidade.Empresa
{
    using Domain.Logic.Entities.Anuidade;
    using Interfaces.Architecture;

    public interface IValidaAnuidadeEmpresaApplication : IBaseApplication<AnuidadeEmpresa>
    {
        AnuidadeEmpresa Validar(int empresaSistemaID);
        AnuidadeEmpresa ValidarComQuadroTecnico(int empresaSistemaID);
    }
}