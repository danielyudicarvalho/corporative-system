namespace Repository.Logic.Context
{
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity;
    using Data.Logic.Context;
    public class AutenticacaoContext : ECreaContext
    {
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<UsuarioHistoricoLogAcesso> UsuarioHistoricoLogAcesso { get; set; }
    }
}
