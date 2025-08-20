namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeTransferirJulgamento()
        {
            if (!EhValido || ProcessoAdministrativo == null) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeTransferirJulgamento();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void TransferirJulgamento(ProcessoAutoInfracao processoAutoInfracaoTransferenciaJulgamento, int usuarioID)
        {
            VerificaSePodeTransferirJulgamento();
            if (!EhValido) return;

            ProcessoMotivo = processoAutoInfracaoTransferenciaJulgamento?.ProcessoMotivo;
            ProcessoMotivoID = processoAutoInfracaoTransferenciaJulgamento?.ProcessoMotivo?.ProcessoMotivoID;
            ProcessoAIInstanciaJulgadora = processoAutoInfracaoTransferenciaJulgamento?.ProcessoAIInstanciaJulgadora;
            ProcessoAIInstanciaJulgadoraID = processoAutoInfracaoTransferenciaJulgamento?.ProcessoAIInstanciaJulgadora?.ProcessoAIInstanciaJulgadoraID;
            Justificativa = processoAutoInfracaoTransferenciaJulgamento?.Justificativa;

            EstadoValidoTransferirJulgamento();
            if (!EhValido) return;

            if (JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any())
            {
                var julgamento = JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last();

                julgamento.Cancelar(usuarioID);
                if (!julgamento.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(julgamento.ObterMensagens());
                    return;
                }
            }

            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, EAcaoProcessoAutoInfracao.Julgamento_transferido, usuarioID);
        }

        public void VerificaSePodeTransferirJulgamento()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            VerificaSeEstaComSituacao(new[] { ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO, ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO });
            if (!EhValido) return;

            if (!JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any() || JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).All(j => j.NivelInstanciaValorID == ENivelInstanciaProcesso.Primeira_Instância)) return;

            AdicionarQuebraDeRegra($"Não é permitido transferir julgamento de processos em {ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao()}!");
        }

        private void EstadoValidoTransferirJulgamento()
        {
            if (string.IsNullOrEmpty(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a Justificativa!");

            if (ProcessoMotivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Motivo!");
            else
            {
                ProcessoMotivo.VerificaSeEstaAtivoESituacaoProcessoAutoInfracaoEhValida(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO);
                if (!ProcessoMotivo.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(ProcessoMotivo.ObterMensagens());
                }
            }

            if (ProcessoAIInstanciaJulgadora == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Instância Julgadora!");
            else
            {
                ProcessoAIInstanciaJulgadora.VerificaSeEstaAtivoSendoPertencendoPrimeiraInstancia();
                if (ProcessoAIInstanciaJulgadora.EhValido) return;

                EhValido = false;
                AdicionarMensagens(ProcessoAIInstanciaJulgadora.ObterMensagens());
            }
        }
    }
}