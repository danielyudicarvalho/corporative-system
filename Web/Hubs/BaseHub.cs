namespace MVC.Hubs
{
    using System.Threading.Tasks;
    using Microsoft.AspNet.SignalR;
    using Domain.Logic.Entities.Autenticacao;

    public class BaseHub<T> : Hub<T> where T : class, new()
    {
        protected UsuarioLogado UsuarioLogado;
        protected IHubContext context { get; }
        private static string _connectionId;
        protected string connectionId => _connectionId ?? Context?.ConnectionId;

        public BaseHub()
        {
            context = GlobalHost.ConnectionManager.GetHubContext(typeof(T).Name);
        }

        public override Task OnConnected()
        {
            _connectionId = Context.ConnectionId;
            return base.OnConnected();
        }
    }
}