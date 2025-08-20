namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Reembolso;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaReembolsoHistoricoMap : EntityTypeConfiguration<DiariaReembolsoHistorico>
    {
        public DiariaReembolsoHistoricoMap()
        {
            HasKey(x => x.DiariaReembolsoHistoricoID);

            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaReembolsoHistorico", "dbo");

            HasRequired(x => x.Reembolso).WithMany(t => t.Historicos).HasForeignKey(x => x.DiariaReembolsoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}