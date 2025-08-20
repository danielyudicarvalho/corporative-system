namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaPrestacaoContaAnaliseMap : EntityTypeConfiguration<DiariaPrestacaoContaAnalise>
    {
        public DiariaPrestacaoContaAnaliseMap()
        {
            HasKey(x => x.DiariaPrestacaoContaAnaliseID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaPrestacaoContaAnalise", "dbo");

            HasRequired(x => x.PrestacaoConta).WithMany(t => t.Analises).HasForeignKey(x => x.DiariaPrestacaoContaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasMany(t => t.Motivos).WithMany().Map(m =>
            {
                m.ToTable("DiariaPrestacaoContaAnaliseMotivo");
                m.MapLeftKey("DiariaPrestacaoContaAnaliseID");
                m.MapRightKey("DiariaMotivoID");
            });
        }
    }
}