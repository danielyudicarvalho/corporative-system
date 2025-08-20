namespace Data.Logic.Modules.DividaAtiva
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class DividaAtivaTermoConfissaoRepository : BaseRepositorio<DividaAtivaTermoConfissao, ECreaContext>, IDividaAtivaTermoConfissaoRepository
    {
        public bool ExisteTermoAtivoPorNumeroProtocolo(string numeroProtocolo)
        {
            return Existe(t => t.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO && t.Numero == numeroProtocolo);
        }

        public bool ExisteTermoAtivoPorTitulo(int tituloID)
        {
            return Existe(t => t.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO && t.Pagamentos.Any(p => p.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO && p.TituloID == tituloID));
        }

        public List<DividaAtivaTermoConfissao> ObterTermosAguardandoAssinatura()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA).ToList();
        }

        public List<DividaAtivaTermoConfissao> ObterTermosComParcelasEmAbertoOuComRetornoOnline()
        {
            return ObterSomente(x => x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA
                && p.BoletoID.HasValue
                && new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE }.Contains(p.Boleto.SituacaoValorID)
                && (!p.SituacaoBaixaValorID.HasValue || p.SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE))).ToList();
        }

        public List<DividaAtivaTermoConfissao> ObterTodosComSituacaoRescindidoNaFaseAdministrativa()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.RESCINDIDO
                                     && x.Pagamentos.Any(p =>
                                         p.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO &&
                                         p.ControlesDePagamentos.Any(cp =>
                                             cp.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO &&
                                             cp.Cobranca.Dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Administrativa)))).ToList();
        }

        public List<DividaAtivaTermoConfissao> ObterTermosComParcelasEmAberto()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO

                                    && x.Pagamentos.Any(pg => pg.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO
                                                           && pg.ControlesDePagamentos.Any(cp => cp.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO
                                                                                            && (cp.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)))

                                    && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA
                                                        && !p.DataPagamento.HasValue && p.DataVencimento < Today)).ToList();
        }

        public IQueryable<DividaAtivaTermoConfissao> ObterTermosComParcelasEmAbertoPorPessoaID(int pessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO
                                     && x.PessoaInteressadoID == pessoaID
                                     && x.TotalParcelasPagas < x.QuantidadeParcela);
        }
    }
}