using Domain.Logic.Entities.Receituario;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class ProdutoComercialMap : EntityTypeConfiguration<ProdutoComercial>
    {
        public ProdutoComercialMap()
        {
            HasKey(t => t.CodigoProdutoIagroID);

            // Properties       

            Property(t => t.Nome).HasMaxLength(256);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("ProdutoComercial");

            Property(t => t.CodigoProdutoIagroID).HasColumnName("CodigoProdutoIagroID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            HasMany(t => t.Unidades).WithMany(t => t.ProdutosComerciais).Map(m =>
            {
                m.ToTable("ProdutoComercialUnidade");
                m.MapLeftKey("CodigoProdutoIagroID");
                m.MapRightKey("CodigoUnidadeMedidaIagroID");
            });

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

        }
    }
}
