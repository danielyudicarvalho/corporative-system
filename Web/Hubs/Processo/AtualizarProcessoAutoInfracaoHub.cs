namespace MVC.Hubs.Processo
{
    public class AtualizarProcessoAutoInfracaoHub : BaseHub<AtualizarProcessoAutoInfracaoHub>
    {
        public void AtualizacaoProcesso(int total, int processados)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).atualizacaoProcesso(total, processados);
        }

        public void IniciandoAtualizacaoProcesso()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).iniciandoAtualizacaoProcesso();
        }

        public void FimAtualizacaoProcesso(string mensagem)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).fimAtualizacaoProcesso(mensagem);
        }
    }
}