namespace MVC.Hubs.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;

    public class AtualizarSituacaoDividaAtivaAdmHub : BaseHub<AtualizarSituacaoDividaAtivaAdmHub>
    {
        public void Atualizacao(DividaAtiva dividaAtiva, int total, int processados)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).atualizacao(total, processados);
        }

        public void AtualizacaoCobrancaAnuidade(int total, int processados)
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