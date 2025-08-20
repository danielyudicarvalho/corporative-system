namespace Domain.Logic.Interfaces.Repository.Modules.Atendimento.Solicitacao
{
    using Architecture;
    using Entities.Atendimento;
    using System.Linq;

    public interface ISolicitacaoRepository : IBaseRepositorio<Solicitacao>
    {
        IQueryable<Solicitacao> ObterSolicitacoesComPagamentoQueNaoExecutouRotina();
    }
}