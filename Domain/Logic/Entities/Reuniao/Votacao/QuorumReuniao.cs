namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System.Linq;

    public partial class Reuniao
    {
        public bool PodeIniciarVerificacaoQuorum()
        {
            return SituacaoValorID == ESituacaoReuniao.INICIADA;
        }

        internal void IniciarVerificacaoQuorum(int usuarioID)
        {

            QuantidadeQuorum = CalcularQuantidadeQuorum(ParticipantesAtivos.ToList());

            VerificaSePodeIniciarVerificacaoQuorum();
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM, usuarioID);
        }

        public bool PodeEncerrarVerificacaoQuorum()
        {
            return SituacaoValorID == ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
        }

        internal void EncerrarVerificacaoQuorum(int usuarioID)
        {
            VerificaSePodeEncerrarVerificacaoQuorum();
            if (!EhValido) return;

            ObterParticipantesAptosParticiparDaVerificacaoDoQuorum().Where(p => !p.SituacaoQuorumValorID.HasValue).ToList().ForEach(participante => participante.InformarAusenciaVerificacaoQuorum(usuarioID));
            AtribuirSituacao(ESituacaoReuniao.EM_ANDAMENTO, usuarioID);
        }

        private void VerificaSePodeIniciarVerificacaoQuorum()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.INICIADA);
            if (!EhValido) return;

            if (QuantidadeQuorum > ObterParticipantesAptosParticiparDaVerificacaoDoQuorum().Count)
            {
                AdicionarQuebraDeRegra($"Ao menos {QuantidadeQuorum} participantes devem ser selecionados para participar da votação!");
                return;
            }

            if (ParticipantesAtivos.All(p => p.AcaoValorID != EAcaoParticipanteReuniao.Preside))
            {
                AdicionarQuebraDeRegra("O presidente da reunião deve ser informado!");
                return;
            }

            var participantesComPermissaoDuplicada = ParticipantesAtivos.Where(p => p.Efetivo != null && p.Efetivo.AcaoValorID == EAcaoParticipanteReuniao.Vota && p.AcaoValorID == EAcaoParticipanteReuniao.Vota).ToList();
            if (!participantesComPermissaoDuplicada.Any()) return;

            AdicionarQuebraDeRegra($"Existe participante efetivo com permissão de votação e com suplente com permissão de votação. Participantes: {string.Join(", ", participantesComPermissaoDuplicada.Select(p => p.Usuario?.Nome))}!");
        }
        private void VerificaSePodeEncerrarVerificacaoQuorum()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM);
            if (!EhValido) return;

            if (ObterParticipantesAptosParticiparDaVerificacaoDoQuorum().Count(p => p.SituacaoQuorumValorID == ESituacaoQuorumParticipante.PRESENTE) >= QuantidadeQuorum) return;

            AdicionarQuebraDeRegra($"A quantidade necessário de quórum de {QuantidadeQuorum} participantes ainda não foi alcançada. A reunião só pode ser encerrada ou continuar com a situação aguardando verificação de quórum!");
        }
    }
}