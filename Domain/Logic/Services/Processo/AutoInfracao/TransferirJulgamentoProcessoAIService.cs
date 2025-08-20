namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes.Processo;
    using Entities.Autenticacao;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao ObterParaTransferirJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao TransferirJulgamento(ProcessoAutoInfracao processoAutoInfracaoTransferenciaJulgamento, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoTransferenciaJulgamento.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracaoTransferenciaJulgamento.ProcessoMotivo = _processoMotivoRepository.ObterPorID(processoAutoInfracaoTransferenciaJulgamento.ProcessoMotivoID ?? 0);
            processoAutoInfracaoTransferenciaJulgamento.ProcessoAIInstanciaJulgadora = _processoInstanciaRepository.ObterPorID(processoAutoInfracaoTransferenciaJulgamento.ProcessoAIInstanciaJulgadoraID ?? 0);

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                var processoAIJulgamento = new ProcessoAIJulgamento(processoAutoInfracao, ENivelInstanciaProcesso.Primeira_Instância, processoAutoInfracaoTransferenciaJulgamento.ProcessoAIInstanciaJulgadora, usuarioLogado.UsuarioID);
                processoAutoInfracao = EnviarParaJulgamento(processoAutoInfracao, processoAIJulgamento, null, processoAutoInfracaoTransferenciaJulgamento.Justificativa, null, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAIJulgamento.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = ReceberProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            return processoAutoInfracao;
        }
    }
}