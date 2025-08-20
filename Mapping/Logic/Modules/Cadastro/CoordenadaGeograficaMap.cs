using System.ComponentModel.DataAnnotations.Schema;
using Domain.Logic.Entities.Cadastro;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro
{
    public class CoordenadaGeograficaMap : EntityTypeConfiguration<CoordenadaGeografica>
    {
        public CoordenadaGeograficaMap()
        {
            ToTable("CoordenadaGeografica", "dbo");
            
            // Primary Key
            HasKey(t => t.CoordenadaGeograficaID);

            Property(t => t.LongitudeGrau).IsRequired();
            Property(t => t.LongitudeMinuto).IsRequired();
            Property(t => t.LongitudeSegundo).IsRequired();
            Property(t => t.TipoPosicaoGeograficaLongitudeValorID)
                .IsRequired()
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            Property(t => t.LatitudeGrau).IsRequired();
            Property(t => t.LatitudeMinuto).IsRequired();
            Property(t => t.LatitudeSegundo).IsRequired();
            Property(t => t.TipoPosicaoGeograficaLatitudeValorID)
                .IsRequired()
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            Ignore(t => t.Latitude);
            Ignore(t => t.Longitude);

        }
    }
}
