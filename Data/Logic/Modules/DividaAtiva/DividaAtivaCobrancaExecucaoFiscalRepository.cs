namespace Data.Logic.Modules.DividaAtiva
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public class DividaAtivaCobrancaExecucaoFiscalRepository : BaseRepositorio<DividaAtivaCobrancaExecucaoFiscal,ECreaContext>, IDividaAtivaCobrancaExecucaoFiscalRepository
    {
        public IQueryable<DividaAtivaCobrancaExecucaoFiscal> ObterDividasEmAbertoQueNaoEstaoParceladasPorPessoaID(int pessoaID)
        {
            var situacoesPagamento = new[]
            {
                ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE
            };

            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL 
                                     && x.DividaAtivaCobranca.FaseValorID ==EFaseDividaAtiva.Executiva
                                    && x.DividaAtivaCobranca.Dividas.Any(dv=>dv.ProcessoAdministrativo.Interessados.Any(i=>i.PessoaID == pessoaID && i.SituacaoValorID == ESituacao.ATIVO))
                                     && (x.DividaAtivaCobranca.ControlePagamentoValido == null ||
                                         x.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissaoID == null ||
                                         x.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID != ESituacaoDividaAtivaTermoConfissao.ATIVO)
                                     && (x.DividaAtivaCobranca.SituacaoPagamentoValorID == null || situacoesPagamento.Contains(x.DividaAtivaCobranca.SituacaoPagamentoValorID ?? 0)));
        }
    }
}
