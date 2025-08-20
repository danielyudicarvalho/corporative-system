namespace MVC.Hubs.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;

    public class AtualizarSituacaoTermoConfissaoHub : BaseHub<AtualizarSituacaoTermoConfissaoHub>
    {
        public void Atualizacao(DividaAtivaTermoConfissao dividaAtivaTermoConfissao, int total, int processados)
        {
            if (!string.IsNullOrWhiteSpace(connectionId)) context.Clients.Client(connectionId).atualizacao(total, processados);
        }

        public void IniciandoAtualizacao()
        {
            if (!string.IsNullOrWhiteSpace(connectionId)) context.Clients.Client(connectionId).iniciandoAtualizacao();
        }

        public void FimAtualizacao(string mensagem)
        {
            if (!string.IsNullOrWhiteSpace(connectionId)) context.Clients.Client(connectionId).fimAtualizacao(mensagem);
        }
    }
}