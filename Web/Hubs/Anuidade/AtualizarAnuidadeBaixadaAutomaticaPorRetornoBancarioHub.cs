namespace MVC.Hubs.Anuidade
{
    public class AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioHub : BaseHub<AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioHub>
    {
        public void ProcessamentoAnuidadeParcelaProfissional(int anuidadeProfissionalParcelaID, bool atualizou, string mensagens)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).processamentoAnuidadeParcelaProfissional(anuidadeProfissionalParcelaID, atualizou, mensagens);
        }

        public void ProcessamentoAnuidadeParcelaEmpresa(int anuidadeEmpresaParcelaID, bool atualizou, string mensagens)
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).processamentoAnuidadeParcelaEmpresa(anuidadeEmpresaParcelaID, atualizou, mensagens);
        }

        public void IniciandoProcessamento()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).iniciandoProcessamento();
        }

        public void FimProcessamento()
        {
            if (!string.IsNullOrWhiteSpace(connectionId))
                context.Clients.Client(connectionId).fimProcessamento();
        }
    }
}