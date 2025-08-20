namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class TipoMap : EntityTypeConfiguration<Tipo>
    {
        public TipoMap()
        {
            // Primary Key
            this.HasKey(t => t.TipoID);

            // Properties
            this.Property(t => t.Descricao).IsRequired().HasMaxLength(50);

            // Table & Column Mappings
            this.ToTable("Tipo");
            this.Property(t => t.TipoID).HasColumnName("TipoID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.Descricao).HasColumnName("Descricao");
        }
    }
}
