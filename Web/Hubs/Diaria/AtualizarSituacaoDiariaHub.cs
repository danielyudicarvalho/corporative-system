namespace MVC.Hubs.Diaria
{
    public class AtualizarSituacaoDiariaHub : BaseHub<AtualizarSituacaoDiariaHub>
    {
        public void AtualizacaoDiaria(int total, int processados)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).atualizacaoProcesso(total, processados);
        }

        public void IniciandoAtualizacaoDiaria()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).iniciandoAtualizacaoProcesso();
        }

        public void FimAtualizacaoDiaria(string mensagem)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).fimAtualizacaoProcesso(mensagem);
        }
    }
}