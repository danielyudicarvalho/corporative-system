namespace Data.Logic.Modules.GestaoDocumento
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using System.Linq;

    public class GeDocPalavraChaveRepository : BaseRepositorio<GeDocPalavraChave, ECreaContext>, IGeDocPalavraChaveRepository
    {
        public IQueryable<GeDocPalavraChave> ObterPalavrasAtivas()
        {
            return ObterSomente(p => p.SituacaoValorID == ESituacaoGeDocPalavraChave.ATIVA);
        }

        public IQueryable<GeDocPalavraChave> ObterPalavrasAtivasPorDescricao(string descricao)
        {
            return ObterPalavrasAtivas().Where(p => p.Descricao.Contains(descricao));
        }

        public bool ExistePalavraChaveAtivaPorDescricao(string descricao)
        {
            return Existe(p => p.SituacaoValorID == ESituacaoGeDocPalavraChave.ATIVA && p.Descricao == descricao);
        }
    }
}