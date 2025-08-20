namespace Domain.Logic.Entities.Art.Tos
{
    using ConstantTypes;
    using ConstantTypes.Art;

    public partial class TipoObraServicoArt
    {
        public bool PodeCancelarDePara()
        {
            return SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO && NovoTipoObraServicoArtID.HasValue;
        }

        internal void CancelarDePara(int usuarioID)
        {
            VerificaSePodeCancelarDePara();
            if (!EhValido) return;

            NovoTipoObraServicoArtID = null;
            NovoTipoObraServicoArt = null;

            AdicionarHistorico(EAcaoTOS.Cancelamento_De_x_Para, usuarioID);
            if (!EhValido) return;

            InformarUsuarioEDataAtualizacao(usuarioID);
        }

        private void VerificaSePodeCancelarDePara()
        {
            VerificaSeEstaComSituacao(ESituacaoTipoObraServicoArt.ATIVO);
            if (!EhValido) return;

            if (NovoTipoObraServicoArtID.HasValue) return;

            AdicionarQuebraDeRegra("A TOS não possui De x Para ativo!");
        }
    }
}