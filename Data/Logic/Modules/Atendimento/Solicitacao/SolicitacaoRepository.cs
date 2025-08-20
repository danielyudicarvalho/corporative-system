namespace Data.Logic.Modules.Atendimento.Solicitacao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Solicitacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.Linq;

    public class SolicitacaoRepository : BaseRepositorio<Solicitacao, ECreaContext>, ISolicitacaoRepository
    {
        public IQueryable<Solicitacao> ObterSolicitacoesComPagamentoQueNaoExecutouRotina()
        {
            return ObterSomente(x => x.Titulos.Any(t => t.Guias.Any(g => !g.Boleto.ExecutouRotinaAposBaixa 
                                                                         && g.NaturezaFinanceira.GrupoParticionamentoID != (int)EGrupoParticionamento.CONFEA__CREA___MS_Anuidade
                                                                         && new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE }.Contains(g.Boleto.SituacaoValorID))));
        }
    }
}