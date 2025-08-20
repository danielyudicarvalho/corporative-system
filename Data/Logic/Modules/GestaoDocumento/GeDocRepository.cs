namespace Data.Logic.Modules.GestaoDocumento
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class GeDocRepository : BaseRepositorio<GeDoc, ECreaContext>, IGeDocRepository
    {
        public GeDoc ObterPorGuid(Guid id)
        {
            return Obter(x => x.Id == id);
        }

        public List<GeDoc> ObterDocumentosAcessoRapido(UsuarioLogado usuarioLogado)
        {
            return ObterDocumentosPorNivelAcessoUsuarioLogado(usuarioLogado).Where(d => d.AcessosRapidos.Any(a => a.SituacaoValorID == ESituacaoGeDocAcessoRapido.ATIVO
                 && a.UsuarioID == usuarioLogado.UsuarioID) || d.ExibirNoAcessoRapido && !d.AcessosRapidos.Any(a => a.UsuarioID == usuarioLogado.UsuarioID && a.SituacaoValorID == ESituacaoGeDocAcessoRapido.CANCELADO)).ToList();
        }

        public List<GeDoc> ObterProcedimentosOuManuaisPorServicoParaExibicaoDeAjuda(int servicoID, UsuarioLogado usuarioLogado)
        {
            return ObterDocumentosPorNivelAcessoUsuarioLogado(usuarioLogado).Where(documento => documento.ServicoID == servicoID).ToList();
        }

        private IQueryable<GeDoc> ObterDocumentosPorNivelAcessoUsuarioLogado(UsuarioLogado usuarioLogado)
        {
            return ObterSomente(d => d.SituacaoValorID == ESituacaoGeDoc.ATIVO
                && (d.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO && !n.PerfilID.HasValue && n.GrupoPerfilValorID == usuarioLogado.GrupoPerfilID)
                || d.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO && n.PerfilID == usuarioLogado.PerfilID && n.GrupoPerfilValorID == usuarioLogado.GrupoPerfilID)));
        }
    }
}