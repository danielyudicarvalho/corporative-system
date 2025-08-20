using Domain.Logic.Entities.Financeiro;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class BancoMap : EntityTypeConfiguration<Banco>
    {
        public BancoMap()
        {
            // Primary Key
            this.HasKey(t => t.BancoID);

            this.Property(t => t.Codigo)
                .IsRequired();
            this.Property(t => t.Nome)
                .IsRequired();

            this.Property(t => t.SituacaoValorID)
                .IsRequired();
            this.Property(t => t.DataCadastro)
                .IsRequired();
            this.Property(t => t.UsuarioCadastroID)
                .IsRequired();
            
            // Table & Column Mappings
            this.ToTable("Banco");
            this.Property(t => t.BancoID).HasColumnName("BancoID");
            this.Property(t => t.Codigo).HasColumnName("Codigo");
            this.Property(t => t.Nome).HasColumnName("Nome");
            
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");            
        }
    }
}