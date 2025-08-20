namespace Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Architecture;
    public interface IDistribuirEmLoteProcessoAIService :  IBaseService<ProcessoAIDistribuicaoLote>
    {
        ProcessoAIDistribuicaoLote GerarLote(ProcessoAIDistribuicaoLote distribuicaoLote, UsuarioLogado usuarioLogado);
        ProcessoAIDistribuicaoLote ProcessarDistribuicao(int processoAIDistribuicaoLoteID, UsuarioLogado usuarioLogado);
    }
}
