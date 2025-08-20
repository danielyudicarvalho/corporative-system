namespace Application.Interfaces.Modules.Diaria.DevolucaoValor
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using ViewModel.Diaria.DevolucaoValor;
    using ViewModel.Diaria.Solicitacao.Visualizar;

    public interface IDiariaDevolucaoValorApplication : IBaseApplication<DiariaSolicitacao>
    {
        SolicitarDevolucaoValorDiariaViewModel ObterParaSolicitarDevolucaoValor(Guid codigo);
        SolicitarDevolucaoValorDiariaViewModel SolicitarDevolucaoValor(SolicitarDevolucaoValorDiariaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDiariaSolicitacaoViewModel CancelarSolicitacaoDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado);
        RealizarDevolucaoValorDiariaViewModel ObterParaRealizarDevolucaoValor(Guid codigo);
        RejeitarDevolucaoValorDiariaViewModel RejeitarDevolucaoValor(RejeitarDevolucaoValorDiariaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDiariaSolicitacaoViewModel DeferirDevolucaoValor(Guid id, UsuarioLogado usuarioLogado);
        RealizarDevolucaoValorDiariaViewModel RealizarDevolucaoValor(RealizarDevolucaoValorDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}