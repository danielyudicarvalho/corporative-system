namespace Data.Logic.Modules.Art
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Interfaces.Repository.Modules.Art;

    public class AtividadeArtRepository : BaseRepositorio<AtividadeArt, ECreaContext>, IAtividadeArtRepository
    {
        public IQueryable<AtividadeArt> ObterAtividadesArt()
        {
            return ObterSomente(x => x.GrupoAtividadeArtID != null).OrderBy(x => x.Descricao);
        }

        public IQueryable<AtividadeArt> ObterAtividadesArtPorTipo(ETipoArt tipoArt)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAtividadeArt.ATIVA && x.TiposArt.Any(u => u.ValorID == (int)tipoArt)).OrderBy(x => x.Descricao);
        }

        public IQueryable<AtividadeArt> ObterAtividadesUtilizadasEmArt()
        {
            return ObterSomente(x => x.AtividadesTecnicasArt.Any()).OrderBy(x => x.Descricao);
        }

        public IQueryable<AtividadeArt> ObterAtividadesArtPorProfissionalID(int profissionalID)
        {
            return ObterSomente(x => x.AtividadesTecnicasArt.Any(u => u.Art.ProfissionalID == profissionalID && !u.Art.Excluido)).OrderBy(x => x.Descricao);
        }

    }
}
