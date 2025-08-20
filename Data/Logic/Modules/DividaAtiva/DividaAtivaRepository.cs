namespace Data.Logic.Modules.DividaAtiva
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;
    public class DividaAtivaRepository : BaseRepositorio<DividaAtiva, ECreaContext>, IDividaAtivaRepository
    {
        public bool ExisteDividaParaOProcessoAdm(string protocolo)
        {
            protocolo = protocolo.RemoveMascara();
            return Existe(x => x.SituacaoValorID != ESituacaoDividaAtiva.EXCLUÍDA && x.ProcessoAdministrativo.NumeroProtocolo == protocolo || x.ProcessoAdministrativo.Protocolo.NumeroProtocolo == protocolo);
        }

        public DividaAtiva ObterPorIDComSituacaoPreCadastro(int dividaAtivaID)
        {
            return Obter(x => x.SituacaoValorID == ESituacaoDividaAtiva.PRÉ_CADASTRO && x.DividaAtivaID == dividaAtivaID);
        }

        public DividaAtiva ObterPorCpfCnpjInteressadoENumeroProcesso(string cpfCnpjInteressado, string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            cpfCnpjInteressado = cpfCnpjInteressado.RemoveMascara();
            var soNumeros = numeroProtocolo.SoNumeros();

            return Obter(x => (x.ProcessoAdministrativo.NumeroProtocolo == numeroProtocolo && !x.ProcessoAdministrativo.ProtocoloID.HasValue || x.ProcessoAdministrativo.NumeroProtocolo == soNumeros)
                && x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj == cpfCnpjInteressado && i.SituacaoValorID == ESituacao.ATIVO));
        }

        public DividaAtiva ObterPorNumeroProtocolo(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            var soNumeros = numeroProtocolo.SoNumeros();

            return ObterUltimo(x => x.ProcessoAdministrativo.NumeroProtocolo == numeroProtocolo && !x.ProcessoAdministrativo.ProtocoloID.HasValue || x.ProcessoAdministrativo.NumeroProtocolo == soNumeros);
        }

        public bool JaCadastrouOSegundoPasso(int dividaAtivaID)
        {
            return Existe(x => x.DividaAtivaID == dividaAtivaID && x.Passos.Any(p => p.PassoValorID == EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo));
        }

        public bool NumeroCDAJaFoiUtilizado(int dividaAtivaID, string numeroCDA)
        {
            var soNumeros = numeroCDA.SoNumeros();

            var situcaoesPermitidas = new[] {ESituacaoDividaAtiva.PRÉ_CADASTRO, ESituacaoDividaAtiva.EXCLUÍDA};

            return Existe(x => !situcaoesPermitidas.Contains(x.SituacaoValorID)
                && x.DividaAtivaID != dividaAtivaID
                && x.Cobrancas.Any(c => new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual }.Contains(c.TipoCobrancaValorID) && (c.CertidaoDividaAtiva.Numero.Equals(numeroCDA) || c.CertidaoDividaAtiva.Numero.Equals(soNumeros))));
        }

        public bool NumeroProcessoJudicialJaFoiCadastrado(string numeroProcessoJudicial, int dividaAtivaCobrancaExecucaoFiscalID)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoDividaAtiva.EXECUÇÃO_FISCAL
                && x.Cobrancas.Any(c => c.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && c.CertidaoDividaAtiva.DividaAtivaCobrancaExecucaoFiscal.NumeroProcessoJudicial == numeroProcessoJudicial
                && c.CertidaoDividaAtiva.DividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID != dividaAtivaCobrancaExecucaoFiscalID));
        }

        public IQueryable<DividaAtiva> ObterComSituacaoCDAGeradaPorCpfCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtiva.CDA_GERADA && x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj == cpfCnpj && i.SituacaoValorID == ESituacao.ATIVO));
        }

        public IQueryable<DividaAtiva> ObterPorIds(List<int> ids)
        {
            return ObterSomente(x => ids.Contains(x.DividaAtivaID));
        }

        public IQueryable<DividaAtiva> ObterProcessosPorDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            return ObterSomente(x => x.DividaAtivaCobrancaValida.ExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID == dividaAtivaCobrancaExecucaoFiscalID);
        }

        public IEnumerable<DividaAtiva> ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcessoParaGerarTermoConfissao(string numeroProcesso, string cpfCnpjInteressado, string nomeInteressado, ETipoProcessoDividaAtivaFisica? tipoProcessoValorID)
        {
            var filtroNumeroProcesso = numeroProcesso.RemoveMascara();
            cpfCnpjInteressado = cpfCnpjInteressado.RemoveMascara();

            Expression<Func<DividaAtiva, bool>> predicado = c => true;
            var situacoesPermitidas = new DividaAtiva().ObterSituacoesPermitidasParaGerarTermoConfissao();
            predicado = predicado.And(x => situacoesPermitidas.Contains(x.SituacaoValorID));
            predicado = predicado.And(x => !x.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissaoID.HasValue);
            predicado = predicado.And(x =>
                x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == null || new[] {ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, ESituacaoPagamentoDividaAtivaCobranca.PARCELADO, ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE}.Contains(x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID.Value));

            if (tipoProcessoValorID.HasValue)
                predicado = predicado.And(x => x.TipoProcessoValorID == (ETipoProcessoDividaAtiva)tipoProcessoValorID);

            if (!string.IsNullOrWhiteSpace(filtroNumeroProcesso))
                predicado = predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo == filtroNumeroProcesso || x.Cobrancas.Any(c=>c.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal && c.ExecucaoFiscal.NumeroProcessoJudicial == numeroProcesso));

            if (!string.IsNullOrWhiteSpace(cpfCnpjInteressado))
                predicado = predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj == cpfCnpjInteressado));

            if (!string.IsNullOrWhiteSpace(nomeInteressado))
                predicado = predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.Nome.Contains(nomeInteressado)));

            return ObterSomenteComPredicado(predicado);
        }

        public IQueryable<DividaAtiva> ObterDividasAguardandoAssinaturaCDAOuAguardandoPrazoCADIN()
        {
            return ObterSomente(x => new[] { ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA, ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN }.Contains(x.SituacaoValorID));
        }

        public IQueryable<DividaAtiva> ObterDividasComCartaDeCobrancaGeradaParaAtualizarDataVencimentoDaCarta()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA && x.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento == null && (x.DividaAtivaCobrancaValida.CartaCobranca.DataRecebimentoAR.HasValue || x.DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmPostagem.UltimoControlePostagem.DataRecebimento != null || x.DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmPostagem.DataPublicacao != null));
        }

        public IQueryable<DividaAtiva> ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida()
        {
            var situacoes = new[] {ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL, ESituacaoPostagem.RECEBIDO_AR};


            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA && x.DividaAtivaCobrancaValida.NotificacaoInscricao.DataPrevisaoInscricaoDividaAtiva == null && situacoes.Contains(x.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID));
        }

        public IQueryable<DividaAtiva> ObterDividasEmPagamentoComBaixaAutomatica()
        {
            //ORIGINAL
            //return ObterSomente(x => x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO && x.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Any(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO));
            //DEVE RETORNAR TAMBEM AS DIVIDAS QUE PASSARAM PARA INADIMPLENTE MAS QUE TIVERAM A BAIXA AUTOMATICA
            return ObterSomente(x => (x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO || x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)
                                    && x.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Any(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO));

        }

        public IQueryable<DividaAtiva> ObterDividasPagasEmCartorioParaAtualizarAnuidade()
        {
            return ObterSomente(x => x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO
                && x.Anuidades.Any(a => a.AnuidadeEmpresaID.HasValue && a.AnuidadeEmpresa.TotalParcelasPagas != a.AnuidadeEmpresa.TotalParcelas ||a.AnuidadeProfissionalID.HasValue && a.AnuidadeProfissional.SituacaoPagamentoValorID != ESituacaoPagamento.Quite || a.Parcelas.Any(p => p.SituacaoValorID == ESituacaoDividaAtivaParcelaRescindida.ATIVO && ((p.AnuidadeEmpresaParcelaID.HasValue && !p.AnuidadeEmpresaParcela.SituacaoBaixaValorID.HasValue) || (p.AnuidadeProfissionalParcelaID.HasValue && !p.AnuidadeProfissionalParcela.SituacaoBaixaValorID.HasValue))))); 
        }

        public IQueryable<DividaAtiva> ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO && x.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumento.DataAssinatura != null);
        }

        public IQueryable<DividaAtiva> ObterDividasEmPagamentoComBoletoVencido()
        {
            return ObterSomente(x => x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO 
                                    && x.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Any(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE 
                                                                                                                        && g.Boleto.DataVencimento < Today));
        }
        public IQueryable<DividaAtiva> ObterDividasInadimplenteComBaixaAutomatica()
        {
            return ObterSomente(x => x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE 
                                    && x.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO));
        }

        public IQueryable<DividaAtiva> ObterDividasDeAnuidadeQueEstaoComSituacaoDoPagamentoPagoEAnuidaeEmAberto()
        {
            return ObterSomente(x => x.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade && x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO
                                     && x.Anuidades.Any(a=>a.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA 
                                                           && (a.AnuidadeEmpresaID.HasValue && a.AnuidadeEmpresa.TotalParcelas != a.AnuidadeEmpresa.TotalParcelasPagas
                                                               || a.AnuidadeProfissionalID.HasValue && a.AnuidadeProfissional.SituacaoPagamentoValorID != ESituacaoPagamento.Quite)));
        }

        public IQueryable<DividaAtiva> ObterDividasAdmEmAbertoQueNaoEstaoParceladasPorPessoaID(int pessoaID)
        {
            var situacoesValidas = new[]
            {
                ESituacaoDividaAtiva.ARQUIVADO, ESituacaoDividaAtiva.EXCLUÍDA, ESituacaoDividaAtiva.EXECUÇÃO_FISCAL,
                ESituacaoDividaAtiva.PRESCRITO, ESituacaoDividaAtiva.PRÉ_CADASTRO, ESituacaoDividaAtiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL
            };

            var situacoesPagamento = new[]
            {
                ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE
            };

            return ObterSomente(x => x.FaseValorID == EFaseDividaAtiva.Administrativa
                                     && !situacoesValidas.Contains(x.SituacaoValorID)
                                     && x.ProcessoAdministrativo.Interessados.Any(i=> i.PessoaID == pessoaID && i.SituacaoValorID == ESituacao.ATIVO)
                                     && !x.Cobrancas.Any(c=>c.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA && c.ControlesDePagamentos.Any(p=>p.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO))
                                     && (x.DividaAtivaCobrancaValida == null || x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == null
                                                                             || situacoesPagamento.Contains(x.DividaAtivaCobrancaValida.SituacaoPagamentoValorID ?? 0)));
        }
    }
}