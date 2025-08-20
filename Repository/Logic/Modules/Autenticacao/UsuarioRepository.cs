namespace Repository.Logic.Modules.Autenticacao
{
    using System;
    using Commons.Log;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Context;
    using IAutenticacao;
    public class UsuarioRepository : RepositorioGenerico<Usuario,AutenticacaoContext>, IUsuarioRepository
    {
        public void GravarLogAcesso(UsuarioHistoricoLogAcesso log)
        {
            try
            {
                context.UsuarioHistoricoLogAcesso.Add(log);
                SalvarAlteracoes();
            }
            catch (Exception exception)
            {
                new NLogLogger().Error(exception);
            }
        }
    }
}
