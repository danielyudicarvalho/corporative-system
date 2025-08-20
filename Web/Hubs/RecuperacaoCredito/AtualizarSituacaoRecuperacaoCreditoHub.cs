namespace MVC.Hubs.RecuperacaoCredito
{
    public class AtualizarSituacaoRecuperacaoCreditoHub : BaseHub<AtualizarSituacaoRecuperacaoCreditoHub>
    {
        public void Atualizacao(int total, int processados)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).atualizacao(total, processados);
        }

        public void IniciandoAtualizacao()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).iniciandoAtualizacao();
        }

        public void FimAtualizacao(string mensagem)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).fimAtualizacao(mensagem);
        }
    }
}