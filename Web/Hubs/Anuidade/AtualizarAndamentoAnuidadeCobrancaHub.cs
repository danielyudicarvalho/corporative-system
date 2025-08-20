namespace MVC.Hubs.Anuidade
{
    using Domain.Logic.Entities.Anuidade.Cobranca;

    public class AtualizarAndamentoAnuidadeCobrancaHub : BaseHub<AtualizarAndamentoAnuidadeCobrancaHub>
    {
        public void AtualizacaoAndamento(AnuidadeCobranca anuidadeCobranca, int total, int processados)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).atualizacaoAndamento(total, processados);
        }

        public void IniciandoAtualizacaoAndamento()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).iniciandoAtualizacaoAndamento();
        }

        public void FimAtualizacaoAndamento(string mensagem)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).fimAtualizacaoAndamento(mensagem);
        }
    }
}