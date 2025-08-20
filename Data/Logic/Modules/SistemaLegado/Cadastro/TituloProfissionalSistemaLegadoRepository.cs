namespace Data.Logic.Modules.SistemaLegado.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;

    public class TituloProfissionalSistemaLegadoRepository : BaseRepositorio<TituloProfissionalSistemaLegado, SistemaLegadoContext>, ITituloProfissionalSistemaLegadoRepository
    {
        public string ObterDescricaoPorCodigo(long codigo)
        {
            return ObterUltimo(t => t.Codigo == codigo)?.Descricao;
        }
    }
}