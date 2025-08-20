namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using Cotacao;

    public partial class DiariaSolicitacao
    {
        internal void VerificaSePodeEscolherPassagem()
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            DiariaCotacaoValida.VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }

        public void EscolherPassagem(DiariaCotacao cotacao, int usuarioID)
        {
            VerificaSePossuiCotacaoValida();
            if (!EhValido) return;

            //Escolheu retornar para cotação
            if (!string.IsNullOrWhiteSpace(cotacao.Justificativa))
            {
                DiariaCotacaoValida.Rejeitar(cotacao.Justificativa, usuarioID);
                if (!DiariaCotacaoValida.EhValido)
                {
                    AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
                    return;
                }

                var novaCotacao = new DiariaCotacao(DiariaCotacaoValida, usuarioID);
                if (!novaCotacao.EhValido)
                {
                    AdicionarQuebrasDeRegra(novaCotacao.ObterMensagens());
                    return;
                }

                AdicionarCotacao(novaCotacao);
                return;
            }

            DiariaCotacaoValida.EscolherPassagem(cotacao.Opcao, usuarioID);
            if (DiariaCotacaoValida.EhValido) return;

            AdicionarQuebrasDeRegra(DiariaCotacaoValida.ObterMensagens());
        }
    }
}