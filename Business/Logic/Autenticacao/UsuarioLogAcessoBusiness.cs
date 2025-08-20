namespace Business.Logic.Autenticacao
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Repository.Logic.Modules.IAutenticacao;
    using Repository.Logic.Modules.Autenticacao;

    public class UsuarioLogAcessoBusiness
    {
        private readonly IUsuarioRepository repository;

        public UsuarioLogAcessoBusiness()
        {
            repository = new UsuarioRepository();
        }

        public void GravarLogAcesso(string action, string controller, string parametro, string url, DateTime dataAcesso, UsuarioLogado usuarioLogado)
        {
            if(usuarioLogado == null) return;

            var log = new UsuarioHistoricoLogAcesso(action,controller,parametro,url,dataAcesso,usuarioLogado);

            if (log.EstadoValido())
                repository.GravarLogAcesso(log);
        }
    }
}
