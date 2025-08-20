using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Mapping.Logic.Modules.Cadastro
{
    public class QualificacaoPJMap : EntityTypeConfiguration<QualificacaoPJ>
    {
        public QualificacaoPJMap()
        {
            ToTable("QualificacaoPJ", "dbo");

            // Primary Key
            this.HasKey(t => t.QualificacaoPJID);

            this.Property(t => t.Nome)
                .IsRequired()
                .HasMaxLength(156);

            this.Property(t => t.QualificacaoPJID).HasColumnName("QualificacaoPJID");
            this.Property(t => t.Nome).HasColumnName("Nome");
        }
    }
}
