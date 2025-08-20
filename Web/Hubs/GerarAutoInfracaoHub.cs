namespace MVC.Hubs
{
    public class GerarAutoInfracaoHub : BaseHub<GerarAutoInfracaoHub>
    {
        public void progressoGeracaoAutoInfracao(int fichaVisitaID, int irregularidadeAtividadeID, string numeroAuto, bool ehValido, string mensagens, double procentagem, string avisos)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).progressoGeracaoAuto(fichaVisitaID, irregularidadeAtividadeID, numeroAuto, ehValido, mensagens, procentagem, avisos);
        }
    }
}