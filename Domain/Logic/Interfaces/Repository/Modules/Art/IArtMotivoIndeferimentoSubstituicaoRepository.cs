namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Entities.Art;
    using Architecture;
    using System.Linq;
    using System.Collections.Generic;
    public interface IArtMotivoIndeferimentoSubstituicaoRepository : IBaseRepositorio<ArtMotivoIndeferimentoSubstituicao>
    {
        IQueryable<ArtMotivoIndeferimentoSubstituicao> ObterMotivosAtivos();
        IQueryable<ArtMotivoIndeferimentoSubstituicao> ObterPorIds(IList<int> ids);
    }
}