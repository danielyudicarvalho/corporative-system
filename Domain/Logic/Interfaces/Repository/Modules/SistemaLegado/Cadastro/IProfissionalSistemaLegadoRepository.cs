namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Entities.Galera;

    public interface IProfissionalSistemaLegadoRepository : IBaseRepositorio<ProfissionalSistemaLegado>
    {
        ProfissionalSistemaLegado ObterPorCpf(string cpf);
    }
}