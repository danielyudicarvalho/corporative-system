using Domain.Logic.ConstantTypes.Art;

namespace Data.Logic.Modules.Art.Tos
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class TipoObraServicoArtRepository : BaseRepositorio<TipoObraServicoArt, ECreaContext>, ITipoObraServicoArtRepository
    {
        public IQueryable<TipoObraServicoArt> ObtemTipoObraServicoArtPorDescricao(string descricao)
        {
            return ObterSomente(x => x.Descricao.Contains(descricao) && x.SituacaoValorID != ESituacaoTipoObraServicoArt.CANCELADO && x.TipoObraServicoArtPaiID == null);
        }

        public IQueryable<TipoObraServicoArt> ObterAtivasPorAtividadeTipoArt(int atividadeArtID, ETipoArt tipoArt)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO
                                     && x.AtividadesArt.Any(a => a.AtividadeArtID == atividadeArtID && a.TipoArtValorID == tipoArt)
                                     && !x.TipoObraServicoArtFilhos.Any());
        }

        public TipoObraServicoArt ObterPorTipo(int tipoObraServicoArtID)
        {
            return Obter(x => x.TipoObraServicoArtID == tipoObraServicoArtID);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosTiposObraServicoPorGrupo(int grupoArtID)
        {
            return ObterSomente(x => x.GrupoArtID == grupoArtID && x.TipoObraServicoArtPaiID == null && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO).OrderBy(u => u.Descricao);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosComplementosPorTipo(int tipoObraServicoArtID)
        {
            return ObterSomente(x => x.TipoObraServicoArtPaiID == tipoObraServicoArtID && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO).OrderBy(u => u.Descricao);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosNaoComplementares()
        {
            return ObterSomente(x => !x.TipoObraServicoArtPaiID.HasValue && !x.TipoObraServicoArtFilhos.Any() && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosComplementares()
        {
            return ObterSomente(x => x.TipoObraServicoArtPaiID.HasValue && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO);
        }

        public bool TipoObraServicoPossuiComplemento(int tipoObraServicoArtID)
        {
            return Existe(x => x.TipoObraServicoArtPaiID == tipoObraServicoArtID && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO);
        }

        public IEnumerable<TipoObraServicoArt> ObterObraServicoOuComplementoTOSVigenteDeParaSelect2(Select2Query select2Query)
        {
            if (!int.TryParse(select2Query.campoFiltro, out var grupoArtID)) return Enumerable.Empty<TipoObraServicoArt>();

            return ObterSomente(x => x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO
                                     && x.GrupoArtID == grupoArtID
                                     && (x.TipoObraServicoArtPaiID.HasValue && x.TipoObraServicoArtPai.Descricao.Contains(select2Query.q) || !x.TipoObraServicoArtFilhos.Any()
                                     && x.Descricao.Contains(select2Query.q)));

        }

        public IEnumerable<TipoObraServicoArt> ObterNovaObraServicoOuComplementoTOSDeParaSelect2(Select2Query select2Query)
        {
            if (!int.TryParse(select2Query.campoFiltro, out var grupoArtID)) return Enumerable.Empty<TipoObraServicoArt>();

            return ObterSomente(x => x.CONFEAID.HasValue
                                     && x.GrupoArtID == grupoArtID
                                     && (x.TipoObraServicoArtPaiID.HasValue && x.TipoObraServicoArtPai.Descricao.Contains(select2Query.q) || !x.TipoObraServicoArtFilhos.Any()
                                         && x.Descricao.Contains(select2Query.q)));
        }

        public IQueryable<TipoObraServicoArt> ObterTodosTiposObraServicoPorGrupoQueAindaNaoPossuamDePara(int grupoArtID, bool utilizadoEmART)
        {

            return ObterSomente(x => x.GrupoArtID == grupoArtID
                                     && x.CONFEAID == null
                                     && x.NovoTipoObraServicoArtID == null
                                     && (x.TipoObraServicoArtPaiID.HasValue || !x.TipoObraServicoArtFilhos.Any())
                                     && (utilizadoEmART && (x.AtividadesTecnicasArt.Any() || x.AtividadesTecnicasArtComplemento.Any()) ||
                                               !utilizadoEmART && !x.AtividadesTecnicasArt.Any() && !x.AtividadesTecnicasArtComplemento.Any())
                                                              ).OrderBy(u => u.Descricao);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosTiposObraServicoPorGrupoComCogidoDoConfea(int grupoArtID)
        {
            return ObterSomente(x => x.GrupoArtID == grupoArtID && (x.TipoObraServicoArtPaiID.HasValue || !x.TipoObraServicoArtFilhos.Any())
                                                                && x.CONFEAID.HasValue).OrderBy(u => u.Descricao);
        }

        public List<TipoObraServicoArt> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.TipoObraServicoArt.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<TipoObraServicoArt>();
            }
        }
    }
}