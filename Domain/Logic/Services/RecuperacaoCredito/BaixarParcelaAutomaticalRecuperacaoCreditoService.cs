namespace Domain.Logic.Services.RecuperacaoCredito
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public partial class RecuperacaoCreditoService
    {
        public void AtualizarPagamentoPorRetornoBancario(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            var atualizarBaixa = new AtualizarSituacaoPagamentoRecuperacaoCredito
            {
                RecuperacoesCreditosRetornoAutomatico = _repository.ObterRecuperacoesParaRealizarBaixaAutomatica().ToList(),
                RecuperacoesCreditosRetornoOnLine = _repository.ObterRecuperacoesParaRealizarBaixaPorRetornoOnline().ToList()
            };

            AtualizarPagamentoPorRetornoBancarioAutomatico(atualizarBaixa, atualizacao, usuarioLogado);
            AtualizarPagamentoPorRetornoBancarioOnline(atualizarBaixa, atualizacao, usuarioLogado);

            atualizarBaixa.EscreverMensagemRetorno();
            fimAtualizacao(atualizarBaixa.MensagemRetorno);
        }

        private void AtualizarPagamentoPorRetornoBancarioAutomatico(AtualizarSituacaoPagamentoRecuperacaoCredito atualizarBaixa, Action<int, int> atualizacao, UsuarioLogado usuarioLogado)
        {
            foreach (var recuperacaoCredito in atualizarBaixa.RecuperacoesCreditosRetornoAutomatico)
            {
                recuperacaoCredito.AtualizarPagamentoPorRetornoBancario(usuarioLogado.UsuarioID);
                if (recuperacaoCredito.EhValido)
                {
                    recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
                    if (recuperacaoCredito.EhValido) atualizarBaixa.AtualizarContadorBaixaAutomatica();
                }

                atualizarBaixa.Processados++;
                atualizacao(atualizarBaixa.ObterTotalRecuperacoes(), atualizarBaixa.Processados);
            }
        }
        private void AtualizarPagamentoPorRetornoBancarioOnline(AtualizarSituacaoPagamentoRecuperacaoCredito atualizarBaixa, Action<int, int> atualizacao, UsuarioLogado usuarioLogado)
        {
            foreach (var recuperacaoCredito in atualizarBaixa.RecuperacoesCreditosRetornoOnLine)
            {
                foreach (var parcela in recuperacaoCredito.ParcelasAtivas.Where(p => p.BoletoID.HasValue && p.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE && !p.SituacaoBaixaValorID.HasValue))
                {
                    recuperacaoCredito.BaixarParcelaManual(parcela.NumeroParcela, usuarioLogado.UsuarioID);
                    if (!recuperacaoCredito.EhValido) break;
                }

                if (recuperacaoCredito.EhValido)
                {
                    recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
                    if (recuperacaoCredito.EhValido) atualizarBaixa.AtualizarContadorBaixaRetornoOnline();
                }

                atualizarBaixa.Processados++;
                atualizacao(atualizarBaixa.ObterTotalRecuperacoes(), atualizarBaixa.Processados);
            }
        }
    }

    internal struct AtualizarSituacaoPagamentoRecuperacaoCredito
    {
        internal List<RecuperacaoCredito> RecuperacoesCreditosRetornoAutomatico { get; set; }
        internal List<RecuperacaoCredito> RecuperacoesCreditosRetornoOnLine { get; set; }
        internal int Processados { get; set; }
        internal int QtdBaixaAutomatica { get; set; }
        internal int QtdBaixaRetornoOnline { get; set; }
        internal string MensagemRetorno { get; set; }

        internal int ObterTotalRecuperacoes()
        {
            return RecuperacoesCreditosRetornoAutomatico.Count + RecuperacoesCreditosRetornoOnLine.Count;
        }

        internal void AtualizarContadorBaixaAutomatica()
        {
            QtdBaixaAutomatica++;
        }

        internal void AtualizarContadorBaixaRetornoOnline()
        {
            QtdBaixaRetornoOnline++;
        }

        internal void EscreverMensagemRetorno()
        {
            MensagemRetorno = string.Empty;

            if (QtdBaixaAutomatica == 0)
                MensagemRetorno += "Nenhuma Recuperação de Crédito foi atualizada por baixa de pagamento automático!<br>";
            else
                MensagemRetorno += $"{QtdBaixaAutomatica} {(QtdBaixaAutomatica > 1 ? "Recuperações de Créditos" : "Recuperação de Crédito")} {(QtdBaixaAutomatica > 1 ? "tiveram" : "teve")} sua situação de pagamento alterada por baixa de arquivo automático!<br>";

            if (QtdBaixaRetornoOnline == 0)
                MensagemRetorno += "Nenhuma Recuperação de Crédito foi atualizada por baixa de pagamento online!<br>";
            else
                MensagemRetorno += $"{QtdBaixaAutomatica} {(QtdBaixaAutomatica > 1 ? "Recuperações de Créditos" : "Recuperação de Crédito")} {(QtdBaixaAutomatica > 1 ? "tiveram" : "teve")} sua situação de pagamento alterada por baixa de arquivo online!<br>";
        }
    }
}