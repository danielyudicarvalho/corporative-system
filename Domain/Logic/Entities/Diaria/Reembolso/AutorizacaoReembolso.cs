namespace Domain.Logic.Entities.Diaria.Reembolso
{
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using static System.DateTime;

    public partial class DiariaReembolso
    {
        public void Indeferir(DiariaAutorizador autorizador, DiariaReembolso indeferirReembolso, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO);
            if (!EhValido) return;

            JustificativaIndeferimento = indeferirReembolso.JustificativaIndeferimento;
            MotivoIndeferimento = indeferirReembolso.MotivoIndeferimento;
            DiariaMotivoIndeferimentoID = indeferirReembolso.MotivoIndeferimento?.DiariaMotivoID;

            EstadoValidoIndeferir();
            if (!EhValido) return;

            AutorizarIndeferir(autorizador, ESituacaoDiariaReembolsoAutorizacao.INDEFERIDO, usuarioID);
        }

        public void Autorizar(DiariaAutorizador autorizador, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO);
            if (!EhValido) return;

            AutorizarIndeferir(autorizador, ESituacaoDiariaReembolsoAutorizacao.AUTORIZADO, usuarioID);
        }

        private void EstadoValidoIndeferir()
        {
            if (string.IsNullOrWhiteSpace(JustificativaIndeferimento))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (MotivoIndeferimento == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
                return;
            }

            MotivoIndeferimento.VerificaSePodeSerUtilizado(ETipoDiariaMotivo.Indeferir_solicitação_de_reembolso);
            if (MotivoIndeferimento.EhValido) return;

            AdicionarQuebrasDeRegra(MotivoIndeferimento.ObterMensagens());
        }
        private void AutorizarIndeferir(DiariaAutorizador autorizador, ESituacaoDiariaReembolsoAutorizacao situacaoAutorizacaoValorID, int usuarioID)
        {
            UsuarioAutorizadorID = usuarioID;
            DataAutorizacao = Now;
            DiariaAutorizadorID = autorizador.DiariaAutorizadorID;
            Autorizador = autorizador;
            SituacaoAutorizacaoValorID = situacaoAutorizacaoValorID;

            var situacaoValorID = SituacaoAutorizacaoValorID == ESituacaoDiariaReembolsoAutorizacao.AUTORIZADO ? ESituacaoDiariaReembolso.AUTORIZADO : ESituacaoDiariaReembolso.INDEFERIDO;
            AtualizarSituacaoGerandoHistorico(EAcaoDiariaReembolso.Autorização_de_Reembolso_Realizada, situacaoValorID, usuarioID);
        }
    }
}