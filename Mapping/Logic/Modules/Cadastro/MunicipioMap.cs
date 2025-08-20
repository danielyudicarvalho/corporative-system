namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;

    public class MunicipioMap : EntityTypeConfiguration<Municipio>
    {
        public MunicipioMap()
        {
            // Primary Key
            this.HasKey(t => t.MunicipioID);

            // Properties
            this.Property(t => t.Nome).IsRequired().HasMaxLength(200);
            this.Property(t => t.MunicipioIBGE).IsRequired();
            this.Property(t => t.UnidadeFederativaID).IsRequired();

            // Table & Column Mappings
            this.ToTable("Municipio");
            this.Property(t => t.Nome).HasColumnName("Nome");
            this.Property(t => t.MunicipioIBGE).HasColumnName("MunicipioIBGE");
            this.Property(t => t.UnidadeFederativaID).HasColumnName("UnidadeFederativaID");
            this.Property(t => t.MunicipioIDGalera).HasColumnName("MunicipioIDGalera");            

            // Relationships
            this.HasRequired(t => t.UnidadeFederativa).WithMany(t => t.Municipios).HasForeignKey(d => d.UnidadeFederativaID);
        }
    }
}
