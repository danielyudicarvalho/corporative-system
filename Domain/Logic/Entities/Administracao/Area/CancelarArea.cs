namespace Domain.Logic.Entities.Administracao
{
    using ConstantTypes;
    using System.Linq;
    using static System.DateTime;

    public partial class Area
    {
        public bool PodeCancelar()
        {
            return SituacaoValorID == ESituacaoArea.ATIVA && !AreasFilhasAtivas.Any();
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoArea.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;

            foreach (var ramal in RamaisAtivos)
            {
                ramal.Cancelar(usuarioID);
                if (ramal.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(ramal.ObterMensagens());
            }
        }

        private void VerificaSePodeCancelar()
        {
            VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
            if (!EhValido) return;

            if (!AreasFilhasAtivas.Any()) return;

            AdicionarQuebraDeRegra($"Não é possível cancelar a área {Descricao} pois ela possui as seguintes áreas filhas: {string.Join(", ", AreasFilhasAtivas.Select(a => $"{a.Descricao}"))}!");
        }
    }
}