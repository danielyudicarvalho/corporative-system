using Domain.Logic.Entities.Financeiro;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class CaixaMap : EntityTypeConfiguration<Caixa>
    {
        public CaixaMap()
        {
            // Primary Key
            this.HasKey(t => t.CaixaID);

            this.Property(t => t.GeraBoleto)
                .IsRequired();

            this.Property(t => t.SituacaoValorID)
                .IsRequired();
            this.Property(t => t.DataCadastro)
                .IsRequired();
            this.Property(t => t.UsuarioCadastroID)
                .IsRequired();

            // Table & Column Mappings
            this.ToTable("Caixa");
            this.Property(t => t.CaixaID).HasColumnName("CaixaID");
            this.Property(t => t.ContaBancariaID).HasColumnName("ContaBancariaID");
            this.Property(t => t.Descricao).HasColumnName("Descricao");
            this.Property(t => t.GeraBoleto).HasColumnName("GeraBoleto");
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasRequired(x => x.ContaBancaria).WithMany().HasForeignKey(x => x.ContaBancariaID);
        }
    }
}