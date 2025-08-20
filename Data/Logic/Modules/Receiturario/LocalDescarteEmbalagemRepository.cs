namespace Data.Logic.Modules.Receiturario
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    public class LocalDescarteEmbalagemRepository : BaseRepositorio<LocalDescarteEmbalagem,ECreaContext>, ILocalDescarteEmbalagemRepository
    {
        public bool ExisteLocal(int localDescarteEmbalagemID)
        {
            return Existe(x => x.LocalDescarteEmbalagemID == localDescarteEmbalagemID && x.SituacaoValorID == ESituacao.ATIVO);
        }

        public IQueryable<LocalDescarteEmbalagem> ObterTodosAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(x => x.Nome).Distinct();
        }
    }
}
