namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalTituloSistemaLegadoMap : EntityTypeConfiguration<ProfissionalTituloSistemaLegado>
    {
        public ProfissionalTituloSistemaLegadoMap()
        {
            HasKey(t => t.ProfissionalTituloSistemaLegadoID);

            Property(t => t.ProfissionalTituloSistemaLegadoID).HasColumnName("ID");
            Property(t => t.ProfissionalSistemaID).HasColumnName("IDprofissional");
            Property(t => t.TituloProfissionalID).HasColumnName("Titulo");

            ToTable("crt16_titulo");

            HasRequired(t => t.ProfissionalSistema).WithMany(t => t.Titulos).HasForeignKey(t => t.ProfissionalSistemaID);
            HasRequired(t => t.Titulo).WithMany().HasForeignKey(t => t.TituloProfissionalID);
        }
    }
}