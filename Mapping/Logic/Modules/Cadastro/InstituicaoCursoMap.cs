namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;

    public class InstituicaoCursoMap : EntityTypeConfiguration<InstituicaoCurso>
    {
        public InstituicaoCursoMap()
        {
            // Primary Key
            this.HasKey(t => t.InstituicaoCursoID);

            // Properties
            this.Property(t => t.CursoID).IsRequired();
            this.Property(t => t.InstituicaoCampusID).IsRequired();

            // Table & Column Mappings
            this.ToTable("InstituicaoCurso");
            this.Property(t => t.CursoID).HasColumnName("CursoID");
            this.Property(t => t.InstituicaoCampusID).HasColumnName("InstituicaoCampusID");

            // Relationships
            this.HasRequired(t => t.Curso).WithMany(x => x.Instituicoes).HasForeignKey(d => d.CursoID);
            this.HasRequired(t => t.InstituicaoCampus).WithMany(x => x.CursosCampus).HasForeignKey(d => d.InstituicaoCampusID);
        }
    }
}
