namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Architecture;
    using Entities.Administracao;
    using System.Linq;

    public interface IPainelControleWbsRepository : IBaseRepositorio<PainelControleWbs>
    {
        IQueryable<PainelControleWbs> ObterAtivos();
    }
}