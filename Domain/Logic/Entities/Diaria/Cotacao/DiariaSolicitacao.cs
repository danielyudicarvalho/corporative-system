namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Cotacao;
    using System.Collections.Generic;

    public partial class DiariaSolicitacao
    {
        public void VerificaSePossuiCotacaoValida()
        {
            if (DiariaCotacaoValida != null) return;

            AdicionarQuebraDeRegra("Não existe solicitação de cotação de passagem!");
        }

        internal void VerificaSePodeInformarCotacaoDePassagens()
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            DiariaCotacaoValida.VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }

        internal void AlterarSituacaoCotacaoDePassagem(DiariaCotacao cotacao, int usuarioID)
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            DiariaCotacaoValida.AlterarSituacao(cotacao, usuarioID);
            if (!DiariaCotacaoValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
                return;
            }

            switch (DiariaCotacaoValida.SituacaoValorID)
            {
                case ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA:
                    JustificativaRejeicaoCorrecao = DiariaCotacaoValida.Justificativa;
                    AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
                    break;
                case ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA:
                case ESituacaoDiariaCotacao.PASSAGEM_EMITIDA:
                    AlterarSituacao(new DiariaSolicitacao { SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO }, usuarioID);
                    break;
            }
        }

        internal void InformarCotacaoDePassagem(string descricao, List<SumarioAnexo> anexos, int usuarioID)
        {
            VerificaSePodeInformarCotacaoDePassagens();
            if (!DiariaCotacaoValida.EhValido) return;

            DiariaCotacaoValida.InformarCotacao(descricao, anexos, usuarioID);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }

        private void AdicionarCotacao(DiariaCotacao cotacao)
        {
            if (cotacao.EstadoValido())
            {
                Cotacoes.Add(cotacao);
                DiariaCotacaoValida = cotacao;
            }
            else
                AdicionarQuebrasDeRegra(cotacao.ObterMensagens());
        }
    }
}