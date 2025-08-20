namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class NivelArtSistemaLegadoMap : EntityTypeConfiguration<NivelArtSistemaLegado>
    {
        public NivelArtSistemaLegadoMap()
        {
            HasKey(t => t.Codigo);

            Property(t => t.Nivel).HasColumnName("Nivel").HasMaxLength(40);

            ToTable("artatuacao");
        }
    }
}