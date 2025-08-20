namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Architecture;
    using Entities.Administracao;
    using System.Linq;
    public interface ICargoRepository : IBaseRepositorio<Cargo>
    {
        IQueryable<Cargo> ObterTodosCargosAtivosPorPessoaID(int pessoaID);
        IQueryable<Cargo> ObterEnquadramentosColaboradores();
        IQueryable<Cargo> ObterAtivosPorNome(string nome);
        IQueryable<Cargo> ObterCargosAtivosPorArea(int areaID);
        IQueryable<Cargo> ObterCargosAtivosQueNaoEstaoVinculadosArea(int areaID);
        IQueryable<Cargo> ObterTodosCargosAtivos();
    }
}