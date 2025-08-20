namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class UnidadeAdministrativaMap : EntityTypeConfiguration<UnidadeAdministrativa>
    {
        public UnidadeAdministrativaMap()
        {
            // Primary Key
            this.HasKey(t => t.UnidadeAdministrativaID);
                        
            // Properties

            // Table & Column Mappings
            this.ToTable("UnidadeAdministrativa");
            this.Property(t => t.UnidadeAdministrativaID).HasColumnName("UnidadeAdministrativaID");
            this.Property(t => t.TipoAdministracaoValorID).HasColumnName("TipoAdministracaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.Descricao).HasColumnName("Descricao");
            
            // Relationships
        }
    }
}
