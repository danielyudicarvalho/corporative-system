namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;

    public class CursoMap : EntityTypeConfiguration<Curso>
    {
        public CursoMap()
        {
            // Primary Key
            this.HasKey(t => t.CursoID);

            // Properties
            this.Property(t => t.Nome).IsRequired().HasMaxLength(256);

            // Table & Column Mappings
            this.ToTable("Curso");
            this.Property(t => t.CursoID).HasColumnName("CursoID");
            this.Property(t => t.Nome).HasColumnName("Nome");
            this.Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");

            // Relationships
            HasOptional(t => t.TituloProfissional).WithMany().HasForeignKey(t => t.TituloProfissionalID);
        }
    }
}
