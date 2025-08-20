using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.GestaoPessoal.VetorRH;

namespace Mapping.Logic.Modules.GestaoPessoal.VetorRH
{
    public class CodigoCalculoMap : EntityTypeConfiguration<CodigoCalculo>
    {
        public CodigoCalculoMap()
        {
            HasKey(t => new {t.numemp, t.codcal});

            //// Table & Column Mappings
            ToTable("r044cal", "vetorh");

            Ignore(x => x.NumeroEmpresaID);
            Ignore(x => x.CodigoCalculoID);
            Ignore(x => x.TipoCalculo);
            Ignore(x => x.DataPagamento);
            Ignore(x => x.DataCompetencia);

            //Property(t => t.NumeroEmpresaID).HasColumnName("numemp").HasColumnType("smallint");
            //Property(t => t.CodigoCalculoID).HasColumnName("codcal").HasColumnType("smallint"); 
            //Property(t => t.TipoCalculo).HasColumnName("tipcal").HasColumnType("smallint").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            //Property(t => t.DataPagamento).HasColumnName("datpag");

        }
    }
}
