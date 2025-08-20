namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using Cotacao;
    using EspeciePagamento;

    public partial class DiariaSolicitacao
    {
        internal void VerificaSePodeAnalisarPassagem()
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            DiariaCotacaoValida.VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }

        public void AnalisarPassagem(DiariaCotacao cotacao, DiariaEspeciePagamento  especiePagamento, int usuarioID)
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            DiariaCotacaoValida.AnalisarPassagem(cotacao, especiePagamento, usuarioID);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }
    }
}