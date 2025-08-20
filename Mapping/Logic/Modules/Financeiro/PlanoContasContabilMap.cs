namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class PlanoContasContabilMap : EntityTypeConfiguration<PlanoContasContabil>
    {
        public PlanoContasContabilMap()
        {
            // Primary Key
            this.HasKey(t => t.PlanoContasContabilID);

            this.Property(t => t.Codigo).IsRequired();
            this.Property(t => t.NomeConta).IsRequired();
            this.Property(t => t.SituacaoValorID).IsRequired();
            this.Property(t => t.DataCadastro).IsRequired();
            this.Property(t => t.UsuarioCadastroID).IsRequired();

            // Table & Column Mappings
            this.ToTable("PlanoContasContabil");
            this.Property(t => t.PlanoContasContabilID).HasColumnName("PlanoContasContabilID");
            this.Property(t => t.Codigo).HasColumnName("Codigo");
            this.Property(t => t.CodigoResumido).HasColumnName("CodigoResumido");
            this.Property(t => t.NomeConta).HasColumnName("NomeConta");
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships                        
        }
    }
}