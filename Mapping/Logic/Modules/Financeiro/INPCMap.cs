using Domain.Logic.Entities.Financeiro;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class INPCMap : EntityTypeConfiguration<INPC>
    {
        public INPCMap()
        {
            // Primary Key
            this.HasKey(t => t.INPCID);

            this.Property(t => t.MesReferencia)
                .IsRequired();
            this.Property(t => t.AnoReferencia)
                .IsRequired();
            this.Property(t => t.Porcentagem)
                .IsRequired();

            this.Property(t => t.SituacaoValorID)
                .IsRequired();
            this.Property(t => t.DataCadastro)
                .IsRequired();
            this.Property(t => t.UsuarioCadastroID)
                .IsRequired();

            // Table & Column Mappings
            this.ToTable("INPC");
            this.Property(t => t.INPCID).HasColumnName("INPCID");
            this.Property(t => t.MesReferencia).HasColumnName("MesReferencia");
            this.Property(t => t.AnoReferencia).HasColumnName("AnoReferencia");
            this.Property(t => t.Porcentagem).HasColumnName("Porcentagem");
            
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships            
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}