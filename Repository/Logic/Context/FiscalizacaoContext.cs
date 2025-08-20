namespace Repository.Logic.Context
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Data.Entity;
    using Data.Logic.Context;
    public class FiscalizacaoContext : ECreaContext
    {
        public DbSet<Area> Area { get; set; }
        public DbSet<AtividadeResponsavelFichaVisita> AtividadeResponsavelFichaVisita { get; set; }
        
    }
}
