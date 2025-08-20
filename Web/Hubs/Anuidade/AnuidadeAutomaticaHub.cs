namespace MVC.Hubs.Anuidade
{
    public class AnuidadeAutomaticaHub : BaseHub<AnuidadeAutomaticaHub>
    {
        public void SendEmpresasSemDebito(int qtdEmpresas)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).progressoEmpresasSemDebito(qtdEmpresas);
        }

        public void SendEmpresasComDebito(int qtdEmpresas)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).progressoEmpresasComDebito(qtdEmpresas);
        }

        public void SendProfissionaisSemDebito(int qtdProfissionais)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).progressoProfissionaisSemDebito(qtdProfissionais);
        }

        public void SendProfissionaisComDebito(int qtdProfissionais)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).progressoProfissionaisComDebito(qtdProfissionais);
        }

        public void SendProcessandoLista(int total, double processados, string erros)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).processandoLista(total, processados, erros);
        }

        public void SendFinalizar(bool f)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).finalizar(f);
        }

        public void SendErro(string mensagem)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).erro(mensagem);
        }
    }
}