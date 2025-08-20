namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Reembolso;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public bool PodeSolicitarReembolso()
        {
            return SituacoesPermitidasPrestarContas().Contains(SituacaoValorID);
        }

        internal void VerificaSePodeSolicitarReembolso()
        {
            VerificaSeEstaComSituacao(SituacoesPermitidasPrestarContas());
        }

        public void SolicitarReembolso(DiariaReembolso reembolsoSolicitacao, int usuarioID)
        {
            VerificaSePodeSolicitarReembolso();
            if (!EhValido) return;

            reembolsoSolicitacao.ConfigurarCamposInsercao(usuarioID);
            reembolsoSolicitacao.Solicitacao = this;
            reembolsoSolicitacao.EstadoValido();
            if (reembolsoSolicitacao.EhValido)
            {
                Reembolsos.Add(reembolsoSolicitacao);
                return;
            }

            AdicionarQuebrasDeRegra(reembolsoSolicitacao.ObterMensagens());
        }
    }
}