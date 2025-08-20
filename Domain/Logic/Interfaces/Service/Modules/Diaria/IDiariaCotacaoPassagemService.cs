namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Cotacao;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    public interface IDiariaCotacaoPassagemService : IBaseService<DiariaSolicitacao>
    {
        DiariaSolicitacao InserirCotacao(Guid id, string descricao, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado);
        DiariaSolicitacao ObterParaVisualizarCotacao(Guid codigo);
        DiariaSolicitacao ObterParaEscolherPassagem(Guid codigo);
        DiariaSolicitacao EscolherPassagem(Guid codigo, DiariaCotacao cotacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao ObterParaAnalisarPassagem(Guid codigo);
        DiariaSolicitacao AnalisarPassagem(Guid codigo, DiariaCotacao cotacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao AlterarSituacao(Guid id, DiariaCotacao cotacao, string nomeBanco, UsuarioLogado usuarioLogado);
        DiariaSolicitacao AutorizarEmissaoPassagem(Guid codigo, UsuarioLogado usuarioLogado);
        DiariaSolicitacao RejeitarEmissaoPassagem(Guid codigo, DiariaCotacao rejeicao, UsuarioLogado usuarioLogado);
    }
}