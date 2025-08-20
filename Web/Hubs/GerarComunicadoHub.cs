namespace MVC.Hubs
{
    public class GerarComunicadoHub : BaseHub<GerarComunicadoHub>
    {
        public void progressoGeracaoComunicado(int fichaVisitaID, int irregularidadeAtividadeID, string numeroComunicado, bool ehValido, string mensagens, double procentagem, string avisos)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).progressoGeracaoComunicado(fichaVisitaID, irregularidadeAtividadeID, numeroComunicado, ehValido, mensagens, procentagem, avisos);
        }
    }
}