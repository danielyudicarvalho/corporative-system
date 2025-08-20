namespace Repository.Logic.Context
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Data.Entity;
    using Data.Logic.Context;

    public class AdministracaoContext : ECreaContext
    {
        public DbSet<Auditoria> Auditoria { get; set; }
        public DbSet<LogSistema> LogSistema { get; set; }
        public DbSet<Versao> Versao { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Perfil> Perfil { get; set; }
        public DbSet<Area> Area { get; set; }
        public DbSet<Servico> Servico { get; set; }

    }
}
