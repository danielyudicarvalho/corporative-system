namespace Data.Logic.Modules.RecuperacaoCredito
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using System.Linq;
    using static System.DateTime;

    public class RecuperacaoCreditoRepository : BaseRepositorio<RecuperacaoCredito, ECreaContext>, IRecuperacaoCreditoRepository
    {
        public bool ExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(int recuperacaoCreditoID, string numeroProcesso)
        {
            return Existe(x => x.RecuperacaoCreditoID != recuperacaoCreditoID && x.DividasAtivas.Any(d => d.SituacaoValorID == ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA && d.NumeroProcesso == numeroProcesso));
        }

        public bool ExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(int recuperacaoCreditoID, string numeroProcesso)
        {
            return Existe(x => x.RecuperacaoCreditoID != recuperacaoCreditoID && x.ProcessoAINumero == numeroProcesso);
        }

        public IQueryable<RecuperacaoCredito> ObterRecuperacoesAguardandoAssinaturaTermoConfissao()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA);
        }

        public IQueryable<RecuperacaoCredito> ObterRecuperacoesParaRealizarBaixaAutomatica()
        {
            return ObterSomente(x => x.Parcelas.Any(p => p.BoletoID.HasValue && p.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO && p.SituacaoBaixaValorID != ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO));
        }

        public IQueryable<RecuperacaoCredito> ObterRecuperacoesParaRealizarBaixaPorRetornoOnline()
        {
            return ObterSomente(x => x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoRecuperacaoCreditoParcela.ATIVA && p.BoletoID.HasValue && p.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE && !p.SituacaoBaixaValorID.HasValue));
        }

        public IQueryable<RecuperacaoCredito> ObterRecuperacoesDeAnuidadeProfissionalEmpresaQuitesParaInserirNaTabelaAnuidade()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoRecuperacaoCredito.ATIVA
                                                        && x.SituacaoPagamentoValorID == ESituacaoPagamentoRecuperacaoCredito.PAGO
                                                            && (!x.Titulo.AnuidadesProfissional.Any() && x.Anuidades.Any(a => a.AnuidadeProfissionalID.HasValue) ||
                                                                !x.Titulo.AnuidadesEmpresa.Any() && x.Anuidades.Any(a => a.AnuidadeEmpresaID.HasValue)
                                                                ));
        }

        public IQueryable<RecuperacaoCredito> ObterRecuperacoesEmPagamentoQueEstaoEmAtraso()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoRecuperacaoCredito.ATIVA
                                     && x.SituacaoPagamentoValorID == ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO
                                     && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoRecuperacaoCreditoParcela.ATIVA 
                                                            && p.DataVencimento < Today && p.DataPagamento == null)
                                     );
        }

        public IQueryable<RecuperacaoCredito> ObterTodasComSituacaoEncaminharParaDividaAtiva()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
        }
    }
}