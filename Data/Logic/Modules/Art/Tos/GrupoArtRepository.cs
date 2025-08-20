namespace Data.Logic.Modules.Art.Tos
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using System.Collections.Generic;
    using System.Linq;

    public class GrupoArtRepository : BaseRepositorio<GrupoArt, ECreaContext>, IGrupoArtRepository
    {
        public IQueryable<GrupoArt> ObtemGrupoArtPorDescricao(string descricao)
        {
            return ObterSomente(x => x.Descricao.Contains(descricao) && x.SituacaoValorID != ESituacaoGrupoArt.CANCELADO && x.GrupoArtPaiID == null);
        }

        public IQueryable<GrupoArt> ObterTodosGrupos()
        {
            return ObterSomente(x => x.GrupoArtPaiID == null && x.SituacaoValorID == ESituacaoGrupoArt.ATIVO).OrderBy(x => x.Descricao);
        }

        public IQueryable<GrupoArt> ObterSubGrupos(int grupoArtID)
        {
            return ObterSomente(x => x.GrupoArtPaiID == grupoArtID && x.SituacaoValorID == ESituacaoGrupoArt.ATIVO).OrderBy(x => x.Descricao);
        }

        public IEnumerable<GrupoArt> ObterNovoGrupoTOSDePara()
        {
            return ObterSomente(x => new[] { ESituacaoGrupoArt.ATIVO, ESituacaoGrupoArt.PENDENTE }.Contains(x.SituacaoValorID) && x.GrupoArtPaiID == null && x.CONFEAID.HasValue).OrderBy(x => x.Descricao);
        }

        public IEnumerable<GrupoArt> ObterNovoSubGrupoTOSDePara(int grupoArtID)
        {
            return ObterSomente(x => x.GrupoArtPaiID == grupoArtID && new[] { ESituacaoGrupoArt.ATIVO, ESituacaoGrupoArt.PENDENTE }.Contains(x.SituacaoValorID) && x.CONFEAID.HasValue).OrderBy(x => x.Descricao);
        }

        public IQueryable<GrupoArt> ObterTodosGruposQueNaoPossuamCodigoDoConfea()
        {
            return ObterSomente(x => x.GrupoArtPaiID.HasValue && x.CONFEAID == null && x.ItensObraServico.Any());
        }

        public IQueryable<GrupoArt> ObterTodosGruposComCogidoDoConfea()
        {
            return ObterSomente(x => x.GrupoArtPaiID.HasValue && x.CONFEAID.HasValue && x.ItensObraServico.Any());
        }
    }
}