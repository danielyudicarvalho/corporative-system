using Domain.Logic.Entities.Cadastro.Curriculo;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Curriculo
{
    public class IdiomaMap : EntityTypeConfiguration<Idioma>
    {
        public IdiomaMap()
        {
            // Primary Key
            this.HasKey(t => t.IdiomaID);

            // Properties
            this.Property(t => t.IdiomaID).IsRequired();
            this.Property(t => t.Nome).IsRequired().HasMaxLength(100);
            this.Property(t => t.SituacaoValorID).IsRequired();                            
            this.Property(t => t.UsuarioCadastroID).IsRequired();
            this.Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            this.ToTable("Idioma");
            this.Property(t => t.IdiomaID).HasColumnName("IdiomaID");
            this.Property(t => t.Nome).HasColumnName("Nome");
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            
            // Relationships
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}

