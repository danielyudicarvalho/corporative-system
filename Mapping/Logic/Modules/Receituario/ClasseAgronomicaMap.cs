using Domain.Logic.Entities.Receituario;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class ClasseAgronomicaMap :  EntityTypeConfiguration<ClasseAgronomica>
    {
        public ClasseAgronomicaMap()
        {
            HasKey(t => t.CodigoClasseIagroID);

            // Properties       

            Property(t => t.Nome).HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();                

            // Table & Column Mappings
            ToTable("ClasseAgronomica");

            Property(t => t.CodigoClasseIagroID).HasColumnName("CodigoClasseIagroID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");


            HasMany(t => t.Agrotoxicos).WithMany(t => t.ClasseAgronomicas).Map(m =>
            {
                m.ToTable("ProdutoComercialClasseAgronomica");
                m.MapLeftKey("CodigoClasseIagroID");
                m.MapRightKey("CodigoProdutoIagroID");
            });

        }
    }
}
