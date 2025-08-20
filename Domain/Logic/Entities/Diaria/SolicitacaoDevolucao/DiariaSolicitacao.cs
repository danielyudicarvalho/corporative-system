namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using SolicitacaoDevolucao;

    public partial class DiariaSolicitacao
    {
        public bool DeveAnalisarDevolucaoDeValores()
        {
            return DevolucaoValorValida != null && DevolucaoValorValida.SituacaoValorID ==
                   ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES;
        }

        internal bool InformouComprovantaDaDevolucaoNaPrestacaoDeContas()
        {
            return DevolucaoValorValida?.PrestacaoContaAnalise?.PossuiComprovanteDevolucaoValor ?? false;
        }

        internal void DeferirDevolucaoDeValores(int usuarioID)
        {
            if (DevolucaoValorValida == null)
            {
                AdicionarQuebraDeRegra("Devolução de valores não encontrada!");
                return;
            }

            DevolucaoValorValida.Deferir(usuarioID);

            if (!DevolucaoValorValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DevolucaoValorValida.ObterMensagens());
                return;
            }

            if (PossuiBloqueioAtivo(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores))
                FinalizarBloqueioPorMotivo(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores,usuarioID);

            if(SituacaoValorID == ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES)
                AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.FINALIZADA,EAcaoDiariaSolicitacao.Atualizar_Situação,usuarioID);
            else
                AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

        }

        internal void RejeitarDevolucaoDeValores(DiariaDevolucaoValorItem devolucao,int usuarioID)
        {
            if (DevolucaoValorValida == null)
            {
                AdicionarQuebraDeRegra("Devolução de valores não encontrada!");
                return;
            }

            DevolucaoValorValida.Rejeitar(devolucao.JustificativaRejeicao,devolucao.ObservacaoRejeicao,devolucao.DiariaMotivoRejeicaoID ?? 0,usuarioID);

            if (!DevolucaoValorValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DevolucaoValorValida.ObterMensagens());
                return;
            }

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

        }
    }
}