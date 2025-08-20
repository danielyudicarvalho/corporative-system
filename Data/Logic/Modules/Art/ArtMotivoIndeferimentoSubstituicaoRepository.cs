namespace Data.Logic.Modules.Art
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using System.Linq;
    public class ArtMotivoIndeferimentoSubstituicaoRepository : BaseRepositorio<ArtMotivoIndeferimentoSubstituicao, ECreaContext>, IArtMotivoIndeferimentoSubstituicaoRepository
    {
        public IQueryable<ArtMotivoIndeferimentoSubstituicao> ObterMotivosAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO);
        }

        public IQueryable<ArtMotivoIndeferimentoSubstituicao> ObterPorIds(IList<int> ids)
        {
            return ObterSomente(x => ids.Contains(x.ArtMotivoIndeferimentoSubstituicaoID) && x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}