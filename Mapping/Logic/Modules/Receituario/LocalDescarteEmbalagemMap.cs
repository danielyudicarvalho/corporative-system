using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Receituario;

namespace Mapping.Logic.Modules.Receituario
{
    public class LocalDescarteEmbalagemMap : EntityTypeConfiguration<LocalDescarteEmbalagem>
    {
        public LocalDescarteEmbalagemMap()
        {
            HasKey(t => t.LocalDescarteEmbalagemID);

            // Properties       

            Property(t => t.Nome).HasMaxLength(156);
            Property(t => t.TipoLocalDescarteEmbalagemValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Table & Column Mappings
            ToTable("LocalDescarteEmbalagem");

            Property(t => t.LocalDescarteEmbalagemID).HasColumnName("LocalDescarteEmbalagemID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");


            HasRequired(t => t.Municipio).WithMany().HasForeignKey(x => x.MunicipioID);

        }
    }
}
