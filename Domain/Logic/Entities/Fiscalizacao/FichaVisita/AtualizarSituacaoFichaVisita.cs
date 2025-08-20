namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Commons.Util;
    using ConstantTypes;
    using Processo.Administrativo;
    using System.Linq;
    public partial class FichaVisita
    {
        internal ESituacaoFichaVisita[] SituacoesPermitidasAtualizarSituacao => new []{ ESituacaoFichaVisita.EM_ANÁLISE, ESituacaoFichaVisita.AGUARDANDO_ASSINATURA, ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA, ESituacaoFichaVisita.PENDENTE };

        public bool PodeAtualizarSituacao()
        {
            return SituacoesPermitidasAtualizarSituacao.Contains(SituacaoValorID);
        }

        public void AtualizarSituacao(ESituacaoFichaVisita situacaoValorID, int usuarioID)
        {
            AtualizarSituacao(new FichaVisitaSituacao(situacaoValorID,usuarioID),  usuarioID);
            if (!EhValido) return;

            EstadoValidoAtualizarSituacao();
        }

        public void AtualizarSituacao(ESituacaoFichaVisita situacaoValorID,int motivoFiscalizacaoID, string justificativa, int usuarioID)
        {
            AtualizarSituacao(new FichaVisitaSituacao(situacaoValorID,motivoFiscalizacaoID,justificativa, usuarioID), usuarioID);
            if (!EhValido) return;

            JustificativaSituacao = justificativa;
            MotivoFiscalizacaoSituacaoID = motivoFiscalizacaoID;

            EstadoValidoAtualizarSituacao();
        }

        public void AtualizarSituacao(ESituacaoFichaVisita situacaoValorID, ProcessoAdministrativo processoAdministrativo, int usuarioID)
        {
            AtualizarSituacao(new FichaVisitaSituacao(situacaoValorID, usuarioID), usuarioID);
            if (!EhValido) return;

            ProcessoAdministrativo = processoAdministrativo;
            ProcessoAdministrativoID = processoAdministrativo?.ProcessoAdministrativoID;

            EstadoValidoAtualizarSituacao();
        }

        public void AdicionarSituacao(ESituacaoFichaVisita situacaoValorID, int usuarioID)
        {
            AdicionarSituacao(new FichaVisitaSituacao(situacaoValorID, usuarioID));
        }

        private void AdicionarSituacao(FichaVisitaSituacao situacao)
        {
            if (situacao.EstadoValido())
            {
                Situacoes.Add(situacao);
                return;
            }

            AdicionarQuebrasDeRegra(situacao.ObterMensagens());
        }


        private void VerificaSePodeAtualizarSituacao()
        {
            if (PodeAtualizarSituacao()) return;

            AdicionarQuebraDeRegra($"A ficha de visita não pode ter a sua situação atualizada pois a mesma está {SituacaoValorID.Descricao()}!");
        }
        private void AtualizarSituacao(FichaVisitaSituacao situacao, int usuarioID)
        {
            VerificaSePodeAtualizarSituacao();
            if (!EhValido) return;

            AdicionarSituacao(situacao);
            if (!EhValido) return;

            SituacaoValorID = situacao.SituacaoValorID;
            JustificativaSituacao = null;
            MotivoFiscalizacaoSituacaoID = null;

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void EstadoValidoAtualizarSituacao()
        {
            if (SituacaoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
                return;
            }

            if (!PodeAtualizarSituacao())
                AdicionarQuebraDeRegra($"Só é permitido atualizar a situação da ficha de visita para as seguintes situações {string.Join(" ou ", SituacoesPermitidasAtualizarSituacao.Select(s => s.Descricao()))}!");

            if (SituacaoValorID == ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA)
                ValidarSituacaoAguardandoDecisaoDaCamara();
        }

        private void ValidarSituacaoAguardandoDecisaoDaCamara()
        {
            if (!ProcessoAdministrativoID.HasValue || ProcessoAdministrativoID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o processo administrativo quando a nova situação for {ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA.Descricao()}!");
            else
            {
                ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
                if (ProcessoAdministrativo.EhValido) return;

                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
            }
        }
    }
}