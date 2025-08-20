namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Entities.Poco.Diaria.Solicitacao;
    using System;

    public interface IAtualizarSituacaoDiariaSolicitacaoService : IBaseService<DiariaSolicitacao>
    {
        AtualizarDiariaSolicitacaoPoco Atualizar(Action<int, int> atualizacaoProcesso, Action<string> fimAtualizacaoProcesso, UsuarioLogado usuarioLogado);
    }
}