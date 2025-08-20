namespace Domain.Logic.Services.RecuperacaoCredito
{
    using System.Collections.Generic;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Poco.RecuperacaoCredito;
    using System;
    using System.Linq;
    using Entities.RecuperacaoCredito;

    public partial class RecuperacaoCreditoService
    {
        public void AtualizarSituacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            var recuperacoesAssinadas = _repository.ObterRecuperacoesAguardandoAssinaturaTermoConfissao().ToList();

            var recuperacoesEmAtraso = _repository.ObterRecuperacoesEmPagamentoQueEstaoEmAtraso().ToList();


            var atualizarSituacaoRecuperacaoCredito = new AtualizarSituacaoRecuperacaoCreditoPoco
            {
                QtdTotalRecuperacoes = recuperacoesAssinadas.Count + recuperacoesEmAtraso.Count
            };

            AtualizaRecuperacaoAssinada(atualizacao, atualizarSituacaoRecuperacaoCredito, recuperacoesAssinadas,usuarioLogado);
            AtualizarRecuperacaoEmAtraso(atualizacao,atualizarSituacaoRecuperacaoCredito,recuperacoesEmAtraso,usuarioLogado);

            atualizarSituacaoRecuperacaoCredito.EscreverMensagemRetorno();
            fimAtualizacao(atualizarSituacaoRecuperacaoCredito.MensagemRetorno);
        }
        
        private void AtualizaRecuperacaoAssinada(Action<int, int> atualizacao, AtualizarSituacaoRecuperacaoCreditoPoco atualizarSituacaoRecuperacaoCredito, List<RecuperacaoCredito> recuperacoes, UsuarioLogado usuarioLogado)
        {
            foreach (var recuperacaoCredito in recuperacoes)
            {
                var situacaoOriginal = recuperacaoCredito.SituacaoValorID;

                recuperacaoCredito.AtualizarSituacao(usuarioLogado.UsuarioID);
                if (recuperacaoCredito.EhValido)
                {
                    recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
                    if (recuperacaoCredito.EhValido && situacaoOriginal != recuperacaoCredito.SituacaoValorID) atualizarSituacaoRecuperacaoCredito.AtualizarContadorAtivada();
                }

                atualizarSituacaoRecuperacaoCredito.Processados++;
                atualizacao(atualizarSituacaoRecuperacaoCredito.QtdTotalRecuperacoes, atualizarSituacaoRecuperacaoCredito.Processados);
            }
        }

        private void AtualizarRecuperacaoEmAtraso(Action<int, int> atualizacao, AtualizarSituacaoRecuperacaoCreditoPoco atualizarSituacaoRecuperacaoCredito, List<RecuperacaoCredito> recuperacoes, UsuarioLogado usuarioLogado)
        {
            foreach (var recuperacaoCredito in recuperacoes)
            {
                var situacaoOriginal = recuperacaoCredito.SituacaoPagamentoValorID;

                recuperacaoCredito.VerificaSeEstaComSituacaoDoPagamento(ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO);
                recuperacaoCredito.VerificaSeEstaAtivaComParcelaVencidaSemPagamento();

                if (recuperacaoCredito.EhValido)
                {
                    recuperacaoCredito.AtribuirSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito.INADIMPLENTE);
                    recuperacaoCredito.AtribuirDataEUsuarioDeAtualizacao(usuarioLogado.UsuarioID);
                }

                if (recuperacaoCredito.EhValido)
                {
                    recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
                    if (recuperacaoCredito.EhValido && situacaoOriginal != recuperacaoCredito.SituacaoPagamentoValorID) atualizarSituacaoRecuperacaoCredito.AtualizarContadorEmAtraso();
                }

                atualizarSituacaoRecuperacaoCredito.Processados++;
                atualizacao(atualizarSituacaoRecuperacaoCredito.QtdTotalRecuperacoes, atualizarSituacaoRecuperacaoCredito.Processados);
            }
        }

    }
}