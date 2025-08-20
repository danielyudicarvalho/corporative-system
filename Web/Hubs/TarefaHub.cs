namespace MVC.Hubs
{
    using Domain.Logic.Entities.Autenticacao;

    public class TarefaHub : BaseHub<TarefaHub>
    {
        public TarefaHub()
        {
        }

        public TarefaHub(UsuarioLogado usuarioLogado)
        {
            context.Groups.Add(connectionId, usuarioLogado.Email);

            foreach (var pa in usuarioLogado.PessoaAreas)
                context.Groups.Add(connectionId, pa.AreaID.ToString());
        }

        public void SendTarefaAbertaParaSetor(int setor, string mensagem)
        {
            context.Clients.Group(setor.ToString()).tarefaAbertaParaSetor(mensagem);
        }

        public void SendTarefaTransferidaParaSetor(int setor, string mensagem)
        {
            context.Clients.Group(setor.ToString()).tarefaTransferidaParaSetor(mensagem);
        }

        public void SendTarefaAtribuidaParaUsuario(string usuario, string mensagem)
        {
            context.Clients.Group(usuario).tarefaAtribuidaParaUsuario(mensagem);
        }
    }
}