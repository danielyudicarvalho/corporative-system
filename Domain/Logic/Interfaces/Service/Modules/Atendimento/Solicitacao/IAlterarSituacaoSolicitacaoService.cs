namespace Domain.Logic.Interfaces.Service.Modules.Atendimento.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Entities.Atendimento;
    using Entities.Autenticacao;
    using System.Collections.Generic;

    public interface IAlterarSituacaoSolicitacaoService : IBaseService<Solicitacao>
    {
        List<Mensagem> AlterarSituacaoAposPagamento(UsuarioLogado usuarioLogado);
    }
}