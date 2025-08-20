namespace Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Collections.Generic;

    public interface IGeDocRepository : IBaseRepositorio<GeDoc>
    {
        GeDoc ObterPorGuid(Guid id);
        List<GeDoc> ObterDocumentosAcessoRapido(UsuarioLogado usuarioLogado);
        List<GeDoc> ObterProcedimentosOuManuaisPorServicoParaExibicaoDeAjuda(int servicoID, UsuarioLogado usuarioLogado);
    }
}