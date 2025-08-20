namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Entities.Galera;

    public interface ITituloProfissionalSistemaLegadoRepository : IBaseRepositorio<TituloProfissionalSistemaLegado>
    {
        string ObterDescricaoPorCodigo(long codigo);
    }
}