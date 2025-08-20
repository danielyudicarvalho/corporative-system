namespace Application.Interfaces.Modules.Processo.AutoInfracao.Distribuicao
{
    using Architecture;
    using Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote.Visualizar;

    public interface IDistribuirEmLoteProcessoAIApplication : IBaseApplication<ProcessoAIDistribuicaoLote>
    {
        DistribuirProcessoAIEmLoteViewModel GerarLote(DistribuirProcessoAIEmLoteViewModel distribuicaoLote, UsuarioLogado usuarioLogado);
        DistribuirProcessoAIEmLoteViewModel ProcessarDistribuicao(int processoAIDistribuicaoLoteID, UsuarioLogado usuarioLogado);
        VisualizarProcessoAIDistribuicaoLoteViewModel ObterPorID(int processoAIDistribuicaoLoteID);
    }
}
