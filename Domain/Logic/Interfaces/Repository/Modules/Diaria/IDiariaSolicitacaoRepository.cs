namespace Domain.Logic.Interfaces.Repository.Modules.Diaria
{
    using Architecture;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IDiariaSolicitacaoRepository : IBaseRepositorio<DiariaSolicitacao>
    {
        DiariaSolicitacao ObterPorGuid(Guid id);
        List<DiariaSolicitacao> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
        DiariaSolicitacao ObterPorProtocolo(string numeroProtocolo);
        IQueryable<DiariaSolicitacao> ObterComSituacaoAguardandoAutorizacaoOuBloqueada();
        IQueryable<DiariaSolicitacao> ObterComSituacaoGerarProcesso();
        IQueryable<DiariaSolicitacao> ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados();
        IQueryable<DiariaSolicitacao> ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas();
        bool BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(int pessoaFisicaID);
        IQueryable<DiariaSolicitacao> ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm();
    }
}