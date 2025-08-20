namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using PrestacaoConta;
    using System.Linq;
    public partial class DiariaSolicitacao
    {
        public bool PodeAnalisarPrestacaoConta()
        {
            return SituacoesQuePermitemAnalisarPrestacaoConta().Contains(SituacaoValorID) && PrestacaoContaValida?.SituacaoValorID == ESituacaoDiariaPrestacaoConta.ATIVA;
        }

        public bool PossuiDevolucaoDeValoresQueImpedeFinalizarSoolicitacao()
        {
            return DevolucaoValorValida != null &&
                   !new[] {ESituacaoDiariaDevolucaoValor.CANCELADA, ESituacaoDiariaDevolucaoValor.FINALIZADA}.Contains(
                       DevolucaoValorValida.SituacaoValorID);
        }

        public void VerificaSePodeAnalisarPrestacaoConta()
        {
            VerificaSeEstaComSituacao(SituacoesQuePermitemAnalisarPrestacaoConta());
            if (!EhValido) return;

            if (PrestacaoContaValida?.SituacaoValorID == ESituacaoDiariaPrestacaoConta.ATIVA) return;

            AdicionarQuebraDeRegra($"A solicitação {Protocolo?.ProtocoloFormatado} não possui prestação de conta {ESituacaoDiariaPrestacaoConta.ATIVA.Descricao().ToLower()}!");
        }

        public void AnalisarPrestacaoConta(DiariaPrestacaoContaAnalise analise, int usuarioID)
        {
            VerificaSePodeAnalisarPrestacaoConta();
            if (!EhValido) return;

            PrestacaoContaValida.Analisar(analise, usuarioID);
            if (!PrestacaoContaValida.EhValido)
            {
                AdicionarQuebrasDeRegra(PrestacaoContaValida.ObterMensagens());
                return;
            }

            ESituacaoDiariaSolicitacao situacao;
            if (analise.SituacaoValorID == ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA)
            {
                FinalizarBloqueioPrestacaoContaNoDeferimento(usuarioID);
                if (!EhValido) return;

                situacao = analise.PossuiSomenteMotivoDeDevolucaoDeValores() || PossuiDevolucaoDeValoresQueImpedeFinalizarSoolicitacao() ? ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES : ESituacaoDiariaSolicitacao.FINALIZADA;
            }
            else
            {
                if (analise.Motivos.Any(m => m.DiariaMotivoID == (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES) && analise.Motivos.Any(m => m.DiariaMotivoID != (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES))
                    situacao = ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES;
                else
                    situacao = ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA;
            }

            AtualizarSituacaoGerandoHistorico(situacao, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }
        private ESituacaoDiariaSolicitacao[] SituacoesQuePermitemAnalisarPrestacaoConta()
        {
            return new[] { ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS, ESituacaoDiariaSolicitacao.REANÁLISE };
        }
        private void FinalizarBloqueioPrestacaoContaNoDeferimento(int usuarioID)
        {
            foreach (var bloqueio in BloqueiosAtivos.Where(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas))
            {
                bloqueio.Finalizar(usuarioID);
                if (bloqueio.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(bloqueio.ObterMensagens());
                return;
            }
        }
    }
}