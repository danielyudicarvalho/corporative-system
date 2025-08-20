namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Entities.Diaria.SolicitacaoDevolucao;
    using System;

    public interface IDiariaDevolucaoSolicitacaoService : IBaseService<DiariaSolicitacao>
    {
        DiariaSolicitacao ObterParaSolicitarDevolucaoValor(Guid codigo);
        DiariaSolicitacao SolicitarDevolucaoValor(Guid codigo, DiariaDevolucaoValor devolucaoSolicitacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao CancelarSolicitacaoDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao ObterParaRealizarDevolucaoValor(Guid codigo);
        DiariaSolicitacao RealizarDevolucaoValor(Guid codigo, DiariaDevolucaoValorItem devolucaoValorItem, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Deferir(Guid id, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Rejeitar(Guid id, DiariaDevolucaoValorItem devolucaoValor, UsuarioLogado usuarioLogado);
    }
}