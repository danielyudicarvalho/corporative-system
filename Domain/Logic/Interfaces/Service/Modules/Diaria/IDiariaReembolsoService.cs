namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.Reembolso;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    public interface IDiariaReembolsoService : IBaseService<DiariaSolicitacao>
    {
        DiariaSolicitacao ObterParaSolicitarReembolso(Guid codigo);
        DiariaSolicitacao SolicitarReembolso(Guid codigo, DiariaReembolso devolucaoSolicitacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        DiariaReembolso ObterParaAnalisarReembolso(Guid codigo, int diariaReembolsoID);
        DiariaSolicitacao Analisar(Guid codigo, DiariaReembolso analisarReembolso, UsuarioLogado usuarioLogado);
        DiariaReembolso Indeferir(DiariaReembolso indeferirReembolso, UsuarioLogado usuarioLogado);
        DiariaReembolso Autorizar(List<DiariaReembolso> reembolsos, UsuarioLogado usuarioLogado);
        DiariaReembolso InformarPagamento(DiariaReembolso diariaReembolsoTela, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}