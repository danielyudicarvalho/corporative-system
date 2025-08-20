namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;
    public partial class DividaAtivaTermoConfissao
    {
        internal void AtualizarSituacaoDeAguardandoAssinaturaParaAtivo(int usuarioID)
        {
            VerificaSePodeAtualizarSituacaoDeAguardandoAssinaturaParaAtivo();
            if (!EhValido) return;

            DataAssinatura = DocumentoTermoConfissao.DataAssinatura;
            AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao.ATIVO, EAcaoDividaAtivaTermoConfissao.Assinado, usuarioID);
            if (!EhValido) return;

            AtualizarSituacaoDePagamentoDosProcessos(ESituacaoPagamentoDividaAtivaCobranca.PARCELADO, usuarioID);
        }

        internal void AtualizarSituacaoParceladoEInadimplente(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO);
            if (!EhValido) return;

            var situacaoPagamento = ObterSituacaoAtualDoPagamento();

            if (situacaoPagamento.HasValue && situacaoPagamento != ESituacaoPagamentoDividaAtivaCobranca.PAGO)
            { 
                AtualizarSituacaoDePagamentoDosProcessos(situacaoPagamento.Value, usuarioID);
                AtribuirUsuarioEDataDeAtualizacao(usuarioID);
            }
        }

        public void AtualizarSituacaoPagamentoParcelas(int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas.Where(p => p.DeveAtualizarSituacaoPagamento()))
            {
                parcela.AtualizarSituacaoPagamento(usuarioID);
                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }

            AtualizarTotalDeParcelasPagas();
            AtribuirUsuarioEDataDeAtualizacao(usuarioID);

            var situacaoPagamento = ObterSituacaoAtualDoPagamento();

            if (!situacaoPagamento.HasValue) return;

            AtualizarSituacaoDePagamentoDosProcessos(situacaoPagamento.Value, usuarioID);
            AtualizarSituacaoDaAnuidadeCobrancaEmDividaAtiva(usuarioID);
        }

        private ESituacaoPagamentoDividaAtivaCobranca? ObterSituacaoAtualDoPagamento()
        {
            if (ParcelasAtivas.Any() && ParcelasAtivas.All(p => p.ParcelaEstaPagaPorBaixaAutomatica))
                return ESituacaoPagamentoDividaAtivaCobranca.PAGO;

            if (ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada))
                return ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;

            if (!ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada))
                return ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;

            return null;
        } 

        private void AtualizarTotalDeParcelasPagas()
        {
            TotalParcelasPagas = ParcelasAtivas.Count(x => x.ParcelaEstaPaga);
        }
        private void VerificaSePodeAtualizarSituacaoDeAguardandoAssinaturaParaAtivo()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA);
            if (!EhValido) return;

            if (DocumentoTermoConfissao.DataAssinatura.HasValue) return;

            AdicionarQuebraDeRegra("É necessário que o documento seja assinado para atualizar a situação do Termo de Confissão de Dívida Ativa!");
        }
        private void AtualizarSituacaoDePagamentoDosProcessos(ESituacaoPagamentoDividaAtivaCobranca situacaoPagamento, int usuarioID)
        {
            foreach (var cobrancaPagamento in PagamentosAtivos)
            {
                foreach (var controlePagamento in cobrancaPagamento.ControlesDePagamentosAtivos)
                {
                    if (controlePagamento.Cobranca.SituacaoPagamentoValorID == situacaoPagamento) continue;

                    controlePagamento.Cobranca.AtribuirSituacaoPagamento(situacaoPagamento, usuarioID);
                    foreach (var dividaAtiva in controlePagamento.Cobranca.Dividas)
                    {
                        dividaAtiva.AdicionarHistorico(EAcaoDividaAtiva.Atualizar_Situação_Pagamento, usuarioID);
                        dividaAtiva.AtribuirUsuarioEDataDeAtualizacao(usuarioID);
                        if (dividaAtiva.EhValido) continue;

                        AdicionarQuebrasDeRegra(dividaAtiva.ObterMensagens());
                    }
                }
            }
        }

        private void AtualizarSituacaoDaAnuidadeCobrancaEmDividaAtiva(int usuarioID)
        {
            foreach (var cobrancaPagamento in PagamentosAtivos)
            {
                foreach (var controlePagamento in cobrancaPagamento.ControlesDePagamentosAtivos)
                {

                    if (controlePagamento.Cobranca.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.PARCELADO) continue;

                    foreach (var dividaAtiva in controlePagamento.Cobranca.Dividas)
                    {
                        if(dividaAtiva.TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade) continue;


                        foreach (var anuidade in dividaAtiva.AnuidadesAtivas)
                        {
                            if (anuidade.AnuidadeEmpresa?.SituacaoValorID == ESituacaoAnuidade.ATIVA)
                            {
                                anuidade.AnuidadeEmpresa.AtribuirSituacaoCobrancaEmDividaAtiva(usuarioID);

                                if(!anuidade.AnuidadeEmpresa.EhValido)
                                    AdicionarQuebrasDeRegra(anuidade.AnuidadeEmpresa.ObterMensagens());
                            }

                            if (anuidade.AnuidadeProfissional?.SituacaoValorID == ESituacaoAnuidade.ATIVA)
                            {
                                anuidade.AnuidadeProfissional.AtribuirSituacaoCobrancaEmDividaAtiva(usuarioID);
                                if (!anuidade.AnuidadeProfissional.EhValido)
                                    AdicionarQuebrasDeRegra(anuidade.AnuidadeProfissional.ObterMensagens());
                            }
                        }
                    }
                }
            }
        }

    }
}