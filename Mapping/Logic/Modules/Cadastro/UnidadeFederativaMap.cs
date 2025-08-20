namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;
    using System.ComponentModel.DataAnnotations.Schema;

    public class UnidadeFederativaMap : EntityTypeConfiguration<UnidadeFederativa>
    {
        public UnidadeFederativaMap()
        {
            // Primary Key
            HasKey(t => t.UnidadeFederativaID);

            // Properties
            Property(t => t.UF).IsRequired().HasMaxLength(2);

            // Table & Column Mappings
            ToTable("UnidadeFederativa");
            Property(t => t.UnidadeFederativaID).HasColumnName("UnidadeFederativaID");
            Property(t => t.UF).HasColumnName("UF");
            Property(t => t.ConselhoRegionalID).HasColumnName("ConselhoRegionalID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
        }
    }
}
