namespace Application.Interfaces.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Galera;

    public interface IProfissionalSistemaLegadoApplication : IBaseApplication<ProfissionalSistemaLegado>
    {
        ProfissionalSistemaLegado ObterPorCpf(string cpf);
    }
}