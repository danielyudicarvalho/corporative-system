using Domain.Logic.Entities.Receituario;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class ClasseToxicologicaMap :  EntityTypeConfiguration<ClasseToxicologica>
    {
        public ClasseToxicologicaMap()
        {
            HasKey(t => t.CodigoClasseToxicologicaIagroID);

            // Properties       

            Property(t => t.Nome).HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();                

            // Table & Column Mappings
            ToTable("ClasseToxicologica");

            Property(t => t.CodigoClasseToxicologicaIagroID).HasColumnName("CodigoClasseToxicologicaIagroID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

        }
    }
}
