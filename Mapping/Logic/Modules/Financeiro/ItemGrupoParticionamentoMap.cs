using Domain.Logic.Entities.Financeiro;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class ItemGrupoParticionamentoMap : EntityTypeConfiguration<ItemGrupoParticionamento>
    {
        public ItemGrupoParticionamentoMap()
        {
            // Primary Key
            this.HasKey(t => t.ItemGrupoParticionamentoID);

            this.Property(t => t.GrupoParticionamentoID)
                .IsRequired();
            this.Property(t => t.PessoaJuridicaID)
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
            this.ToTable("ItemGrupoParticionamento");
            this.Property(t => t.ItemGrupoParticionamentoID).HasColumnName("ItemGrupoParticionamentoID");
            this.Property(t => t.GrupoParticionamentoID).HasColumnName("GrupoParticionamentoID");
            this.Property(t => t.PessoaJuridicaID).HasColumnName("PessoaJuridicaID");            
            this.Property(t => t.Porcentagem).HasColumnName("Porcentagem");

            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasRequired(x => x.GrupoParticionamento).WithMany(x => x.Itens).HasForeignKey(x => x.GrupoParticionamentoID);
            HasRequired(x => x.PessoaJuridica).WithMany().HasForeignKey(x => x.PessoaJuridicaID);            
        }
    }
}