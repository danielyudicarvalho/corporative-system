namespace Repository.Logic.Context
{
    using Data.Logic.Context;
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity;
    public class AtendimentoContext : ECreaContext
    {
        public DbSet<Solicitacao> Solicitacao { get; set; }
    }
}
