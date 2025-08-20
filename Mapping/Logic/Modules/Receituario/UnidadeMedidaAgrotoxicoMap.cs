using Domain.Logic.Entities.Receituario;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class UnidadeMedidaAgrotoxicoMap : EntityTypeConfiguration<UnidadeMedidaAgrotoxico>
    {
        public UnidadeMedidaAgrotoxicoMap()
        {
            HasKey(t => t.CodigoUnidadeMedidaIagroID);

            // Properties
            Property(t => t.Nome).HasMaxLength(100);
            Property(t => t.Sigla).HasMaxLength(20);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("UnidadeMedidaAgrotoxico");

            Property(t => t.CodigoUnidadeMedidaIagroID).HasColumnName("CodigoUnidadeMedidaIagroID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.Sigla).HasColumnName("Sigla");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

        } }
    }
