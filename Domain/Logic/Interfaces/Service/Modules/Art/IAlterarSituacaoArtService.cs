namespace Domain.Logic.Interfaces.Service.Modules.Art
{
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.Art;
    using System.Collections.Generic;
    using Commons.Util;
    public interface IAlterarSituacaoArtService : IBaseService<Art>
    {
        List<Mensagem> AlterarSituacaoAposPagamento(UsuarioLogado usuarioLogado);
        Art AlterarSituacaoConcluidaPorFaltaDePagamento(int artID, UsuarioLogado usuarioLogado);
    }
}