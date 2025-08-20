namespace MVC.Hubs
{

    //public class ChatHub : Hub
    //{
    //    private UsuarioBusiness _usuarioBusiness;
    //    private UsuarioBusiness usuarioBusiness { get { return _usuarioBusiness ?? (_usuarioBusiness = new UsuarioBusiness()); } }

    //    public void Send(int usuarioID, string mensagem)
    //    {
    //        Usuario usuario = usuarioBusiness.Obter(usuarioID);
    //        string msg = string.Format("<b>{0}</b>: {1}", usuario.PessoaFisica.Nome.Split(' ').GetValue(0), mensagem);
    //        Clients.All.chat(msg);
    //    }
    //}
}