namespace Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento
{
    using Architecture;
    using Entities.GestaoDocumento;
    using System.Linq;

    public interface IGeDocPalavraChaveRepository : IBaseRepositorio<GeDocPalavraChave>
    {
        IQueryable<GeDocPalavraChave> ObterPalavrasAtivas();
        IQueryable<GeDocPalavraChave> ObterPalavrasAtivasPorDescricao(string descricao);
        bool ExistePalavraChaveAtivaPorDescricao(string descricao);
    }
}