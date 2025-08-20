namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using System.Linq;
    using Architecture;
    using Entities.Cadastro;

    public interface IEntidadeClasseRepository : IBaseRepositorio<EntidadeClasse>
    {
        IQueryable<EntidadeClasse> ObterTodasAtivas();
    }
}