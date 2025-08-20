namespace MVC.Hubs
{
    using Domain.Logic.Entities.Financeiro.Boleto;

    public class BaixaAutomaticaHub : BaseHub<BaixaAutomaticaHub>
    {
        public void InicioProcessamentoArquivos()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).inicioProcessamentoArquivos();
        }

        public void FimProcessamentoArquivos()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).fimProcessamentoArquivos();
        }

        public void AtualizacaoProcessamentoBaixaArquivo(int total, int qtdProcessados, int qtdBaixada, string erros, Boleto boleto)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).atualizacaoProcessamentoBaixaArquivo(total, qtdProcessados, qtdBaixada, erros);
        }
    }
}