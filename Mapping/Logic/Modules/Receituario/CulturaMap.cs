using Domain.Logic.Entities.Receituario;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class CulturaMap : EntityTypeConfiguration<Cultura>
    {
        public CulturaMap()
        {
            HasKey(t => t.CodigoCulturaIagroID);

            // Properties       

            Property(t => t.Nome).HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("Cultura");

            Property(t => t.CodigoCulturaIagroID).HasColumnName("CodigoCulturaIagroID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

        } }
    }
