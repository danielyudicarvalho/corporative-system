namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Architecture;
    using ConstantTypes.Art;
    using Entities.Art;
    using System.Linq;

    public interface  IUnidadeAtividadeArtRepository : IBaseRepositorio<UnidadeAtividadeArt>
    {
        IQueryable<UnidadeAtividadeArt> ObterUnidadesArtPorTipo(ETipoArt tipoArt);
        IQueryable<UnidadeAtividadeArt> ObterUnidadesAtivas();
    }
}