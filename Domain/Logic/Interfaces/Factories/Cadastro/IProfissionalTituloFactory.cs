using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Domain.Logic.Interfaces.Factories.Cadastro
{
    public interface IProfissionalTituloFactory
    {
        ProfissionalTitulo ProfissionalTituloValido { get; }
    }
}