namespace Application.Interfaces.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    public interface IAtualizarDataPrevisaoTermoInicialProcessoAIApplication :IBaseApplication<ProcessoAutoInfracao>
    {
        AtualizarProcessoAIViewModel AtulizarDataPrevisaoTermoInicialDosProcessos(UsuarioLogado usuarioLogado);
    }
}
