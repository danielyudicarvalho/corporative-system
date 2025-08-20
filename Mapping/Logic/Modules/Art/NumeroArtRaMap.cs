namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class NumeroArtRaMap : EntityTypeConfiguration<NumeroArtRa>
    {
        public NumeroArtRaMap()
        {
            // Primary Key
            this.HasKey(t => t.Numero);

            // Properties
            this.Property(t => t.Numero).IsRequired();

            // Table & Column Mappings
            this.ToTable("NumeroArtRa");
            this.Property(t => t.Numero).HasColumnName("Numero");
            this.Property(t => t.Exercicio).HasColumnName("Exercicio");
            this.Property(t => t.Sequencial).HasColumnName("Sequencial");
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");

            // Relationships
            this.HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            //Colunas não Mapeadas
        }
    }
}
