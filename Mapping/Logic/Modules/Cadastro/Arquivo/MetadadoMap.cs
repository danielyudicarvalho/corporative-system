namespace Mapping.Logic.Modules.Cadastro.Arquivo
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System.ComponentModel.DataAnnotations.Schema;

    public class MetadadoMap : EntityTypeConfiguration<Metadado>
    {
        public MetadadoMap()
        {
            HasKey(t => t.MetadadoID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(250);
            Property(t => t.TipoMetaDadoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Metadado", "dbo");

            HasRequired(t => t.Documento).WithMany(t=>t.Metadados).HasForeignKey(t => t.DocumentoID);
        }
    }
}