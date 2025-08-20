namespace Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao
{
    using System.Collections.Generic;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Architecture;
    public interface IAtualizarDataPrevisaoTermoInicialProcessoAIService : IBaseService<ProcessoAutoInfracao>
    {
        IList<Mensagem> AtulizarDataPrevisaoTermoInicialDosProcessos(UsuarioLogado usuarioLogado);
    }
}
