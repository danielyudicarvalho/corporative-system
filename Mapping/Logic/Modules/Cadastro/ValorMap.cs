namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ValorMap : EntityTypeConfiguration<Valor>
    {
        public ValorMap()
        {
            // Primary Key
            HasKey(t => t.ValorID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(200);

            // Table & Column Mappings
            ToTable("Valor");
            Property(t => t.ValorID).HasColumnName("ValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoID).HasColumnName("TipoID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.Ordem).HasColumnName("Ordem");

            HasRequired(t => t.Tipo).WithMany(t => t.Valores).HasForeignKey(t => t.TipoID);
        }
    }
}
