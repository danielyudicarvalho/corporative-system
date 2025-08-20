namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;

    public partial class DiariaCotacao
    {
        public bool PodeEscolherPassagem()
        {
            return SituacaoValorID == ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM;
        }

        internal void EscolherPassagem(string opcao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM);
            if (!EhValido) return;

            Opcao = opcao;

            EstadoValidoEscolherPassagem();
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaCotacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM, EAcaoDiariaCotacao.Escolha_de_Passagem, usuarioID);
        }

        internal void Rejeitar(string justificativa, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM);
            if (!EhValido) return;

            Justificativa = justificativa;

            EstadoValidoRejeitarCotacao();
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaCotacao.REJEITADA, EAcaoDiariaCotacao.Escolha_de_Passagem, usuarioID);
        }

        private void EstadoValidoRejeitarCotacao()
        {
            if (!string.IsNullOrWhiteSpace(Justificativa)) return;

            AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
        }
        private void EstadoValidoEscolherPassagem()
        {
            if (!string.IsNullOrWhiteSpace(Opcao)) return;

            AdicionarQuebraDeRegra("Obrigatório informar a opção!");
        }
    }
}