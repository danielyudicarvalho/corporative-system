using System.Collections.Generic;
using System.Linq;
using Domain.Logic.Entities.Autenticacao;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAdministracao.Notificacao;

namespace Repository.Logic.Modules.Administracao.Notificacao
{
    using Domain.Logic.Entities.Administracao.Notificacao;
    public class NotificacaoRepository : RepositorioGenerico<Notificacao, AdministracaoContext>, INotificacaoRepository
    {
        public bool InserirNotificacao(Notificacao entidade)
        {
            if (entidade.Usuarios.Any())
            {
                var usuarios = entidade.Usuarios;
                entidade.Usuarios = new List<Usuario>();
                foreach (var usu in usuarios)
                    entidade.Usuarios.Add(context.Usuario.First(x => x.UsuarioID == usu.UsuarioID));
            }

            if (entidade.Perfis.Any())
            {
                var perfis = entidade.Perfis;
                entidade.Perfis = new List<Perfil>();
                foreach (var perfil in perfis)
                    entidade.Perfis.Add(context.Perfil.First(x => x.PerfilID == perfil.PerfilID));
            }

            dbSet.Add(entidade);

            return SalvarAlteracoes();

        }

    }
}
