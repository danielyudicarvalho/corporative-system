namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.PrestacaoConta;
    using Entities.Diaria.Solicitacao;
    using System;
    public interface IPrestacaoContaDiariaService : IBaseService<DiariaSolicitacao>
    {
        DiariaSolicitacao ObterParaAnalisarPrestacaoConta(Guid codigo);
        DiariaSolicitacao ObterParaInserirPrestacaoConta(Guid id);
        DiariaSolicitacao Inserir(Guid id,DiariaPrestacaoConta prestacao, string nomeBanco, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Analisar(Guid viewModelCodigo, DiariaPrestacaoContaAnalise analise, Anexo anexoRelatorioViagem, string nomeBanco, UsuarioLogado usuarioLogado);

        DiariaSolicitacao Confirmar(List<Guid> solicitacoes, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Confirmar(Guid diariaSolicitacaoID,string observacao, UsuarioLogado usuarioLogado);
        DiariaSolicitacao Refazer(Guid diariaSolicitacaoID, string justificativa, UsuarioLogado usuarioLogado);
    }
}