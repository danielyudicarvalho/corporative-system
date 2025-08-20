namespace Data.Logic.Modules.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using System.Linq;

    public class UnidadeAtividadeArtRepository : BaseRepositorio<UnidadeAtividadeArt, ECreaContext>, IUnidadeAtividadeArtRepository
    {
        public IQueryable<UnidadeAtividadeArt> ObterUnidadesArtPorTipo(ETipoArt tipoArt)
        {
            return ObterUnidadesAtivas().Where(x => x.TiposArt.Any(u => u.ValorID == (int)tipoArt)).OrderBy(x => x.Descricao);
        }

        public IQueryable<UnidadeAtividadeArt> ObterUnidadesAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoUnidadeAtividadeArt.ATIVO).OrderBy(x => x.Descricao);
        }
    }
}