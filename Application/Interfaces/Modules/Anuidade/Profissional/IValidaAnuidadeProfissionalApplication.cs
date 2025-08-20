namespace Application.Interfaces.Modules.Anuidade.Profissional
{
    using Domain.Logic.Entities.Anuidade;
    using Interfaces.Architecture;

    public interface IValidaAnuidadeProfissionalApplication : IBaseApplication<AnuidadeProfissional>
    {
        AnuidadeProfissional Validar(int profissionalID);
    }
}