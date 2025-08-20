namespace Data.Logic.Modules.Art.Cub
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art.Cub;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;

    public class ReferenciaCalculoCubRepository : BaseRepositorio<ReferenciaCalculoCub, ECreaContext>, IReferenciaCalculoCubRepository
    {
        public ReferenciaCalculoCub ObterUltimaReferenciaAtiva()
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}