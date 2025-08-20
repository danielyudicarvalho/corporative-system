namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;

    public partial class DiariaCotacao
    {
        public bool PodeAutorizarEmissaoPassagem()
        {
            return SituacaoValorID == ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO;
        }

        public void AutorizarEmissaoPassagem(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO);
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaCotacao.AUTORIZADA, EAcaoDiariaCotacao.Autorização_emissão_de_passagem, usuarioID);
        }

        public void RejeitarEmissaoPassagem(DiariaCotacao rejeicao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO);
            if (!EhValido) return;

            Motivo = rejeicao.Motivo;
            DiariaMotivoID = rejeicao.Motivo?.DiariaMotivoID;
            Justificativa = rejeicao.Justificativa;

            EstadoValidoRejeitarEmissaoPassagem();
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaCotacao.NÃO_AUTORIZADA, EAcaoDiariaCotacao.Autorização_emissão_de_passagem, usuarioID);
        }

        private void EstadoValidoRejeitarEmissaoPassagem()
        {
            if (Motivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else
            {
                Motivo.VerificaSeEstaComSituacao(ESituacaoDiariaMotivo.ATIVO);
                if (!Motivo.EhValido)
                    AdicionarQuebrasDeRegra(Motivo.ObterMensagens());
            }

            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
        }
    }
}