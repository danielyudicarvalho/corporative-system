
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    using Domain.Logic.Entities.Receituario;

    public class ProdutoCulturaDiagnosticoMap : EntityTypeConfiguration<ProdutoCulturaDiagnostico>
    {
        public ProdutoCulturaDiagnosticoMap()
        {
            HasKey(t => new { t.CodigoCulturaIagroID, t.CodigoDiagnosticoIagroID, t.CodigoProdutoIagroID });

            // Properties       


            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("ProdutoCulturaDiagnostico");

            Property(t => t.CodigoCulturaIagroID).HasColumnName("CodigoCulturaIagroID");
            Property(t => t.CodigoProdutoIagroID).HasColumnName("CodigoProdutoIagroID");
            Property(t => t.CodigoDiagnosticoIagroID).HasColumnName("CodigoDiagnosticoIagroID");

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            HasRequired(t => t.ProdutoComercial)
                .WithMany(t => t.ProdutoCulturaDiagnosticos)
                .HasForeignKey(t => t.CodigoProdutoIagroID);

            HasRequired(t => t.Diagnostico)
                .WithMany(t => t.ProdutoCulturaDiagnosticos)
                .HasForeignKey(t => t.CodigoDiagnosticoIagroID);

            HasRequired(t => t.Cultura)
                .WithMany()
                .HasForeignKey(t => t.CodigoCulturaIagroID);


            HasRequired(t => t.UsuarioCadastro)
             .WithMany()
             .HasForeignKey(t => t.UsuarioCadastroID);

            HasOptional(t => t.UsuarioAtualizacao)
               .WithMany()
               .HasForeignKey(t => t.UsuarioAtualizacaoID);

            Ignore(x => x.UsuarioLogado);

        }
    }
}
