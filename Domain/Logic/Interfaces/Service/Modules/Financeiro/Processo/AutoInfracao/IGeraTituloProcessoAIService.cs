namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Processo.AutoInfracao;

    public interface IGeraTituloProcessoAIService : IBaseService<Titulo>
    {
        Titulo Gerar(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado);
        Titulo GerarParcelamento(ProcessoAutoInfracao processoAutoInfracao, int quantidadeDeParcelas,UsuarioLogado usuarioLogado);
    }
}