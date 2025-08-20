namespace MVC.Hubs.Reuniao
{
    using System;

    public class AcompanharVotacaoReuniaoHub : BaseHub<AcompanharVotacaoReuniaoHub>
    {
        public void votacaoEncerrada(Guid codigoReuniao)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).votacaoEncerrada(codigoReuniao);
        }

        public void votacaoParticipanteRealizada(Guid codigoParticipante)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).votacaoParticipanteRealizada(codigoParticipante);
        }

        public void votacaoParticipantePresidenteRealizada(Guid codigoParticipante, int? votoValorID, string descricaoOpcaoVotada)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).votacaoParticipantePresidenteRealizada(codigoParticipante, votoValorID, descricaoOpcaoVotada);
        }

        public void presencaParticipanteRealizada(Guid codigoReuniao, Guid codigoParticipante)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).presencaParticipanteRealizada(codigoReuniao, codigoParticipante);
        }

        public void iniciarVerificacaoQuorumOuVotacao(Guid codigoReuniao)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).iniciarVerificacaoQuorumOuVotacao(codigoReuniao);
        }
    }
}