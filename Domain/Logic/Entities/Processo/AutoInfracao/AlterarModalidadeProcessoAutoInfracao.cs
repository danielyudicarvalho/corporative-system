namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeAlterarModalidade()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal void AlterarModalidade(ProcessoAutoInfracao processoAutoInfracaoTela, int usuarioID)
        {
            VerificaSePodeAlterarModalidade();
            if (!EhValido) return;

            var modalidadeOriginal = ModalidadeValorID;

            ModalidadeValorID = processoAutoInfracaoTela.ModalidadeValorID;
            if (modalidadeOriginal.HasValue)
            {
                JustificativaModalidade = processoAutoInfracaoTela.JustificativaModalidade;
                ProcessoMotivoModalidade = processoAutoInfracaoTela.ProcessoMotivoModalidade;
                ProcessoMotivoModalidadeID = processoAutoInfracaoTela.ProcessoMotivoModalidadeID;
            }

            EstadoValidoAlterarModalidade(modalidadeOriginal);
            if (!EhValido) return;

            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAutoInfracao.Alterar_Modalidade, usuarioID);
            if (!EhValido) return;

            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        private void EstadoValidoAlterarModalidade(EModalidadeCurso? modalidadeOriginal)
        {
            if (!ModalidadeValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a modalidade!");

            if (!modalidadeOriginal.HasValue) return;

            if (modalidadeOriginal == ModalidadeValorID)
                AdicionarQuebraDeRegra("Obrigatório informar uma modalidade diferente da atual!");

            if (string.IsNullOrWhiteSpace(JustificativaModalidade))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (!ProcessoMotivoModalidadeID.HasValue || ProcessoMotivoModalidade == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else
            {
                ProcessoMotivoModalidade.VerificaSeEstaAtivoEAcaoProcessoAIValida(EAcaoProcessoAutoInfracao.Alterar_Modalidade);
                if (ProcessoMotivoModalidade.EhValido) return;

                AdicionarQuebrasDeRegra(ProcessoMotivoModalidade.ObterMensagens());
            }
        }
        private void VerificaSePodeAlterarModalidade()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
    }
}