namespace Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao;
    using System;

    public interface IAtualizarProcessoAIService : IBaseService<ProcessoAutoInfracao>
    {
        AtualizarProcessoAIPoco AtualizarProcessos(Action<int, int> atualizacaoProcesso, Action<string> fimAtualizacaoProcesso, UsuarioLogado usuarioLogado);
    }
}