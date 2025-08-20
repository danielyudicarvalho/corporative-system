namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Entities.Autenticacao;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamento julgamentoTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(julgamentoTela.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            julgamentoTela.ProcessoMotivo = julgamentoTela.ProcessoMotivoID.HasValue ? _processoMotivoRepository.ObterPorID(julgamentoTela.ProcessoMotivoID.Value) : null;
            processoAutoInfracao.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (_repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagemDeSucesso("Alteração da situação do julgamento realizada com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível alterar a situação do julgamento!");

            return processoAutoInfracao;
        }
    }
}