namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ArtCidadeSistemaLegadoMap : EntityTypeConfiguration<ArtCidadeSistemaLegado>
    {
        public ArtCidadeSistemaLegadoMap()
        {
            HasKey(t => t.Codigo);

            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.Cidade).HasColumnName("cidade").HasMaxLength(50);
            Property(t => t.Uf).HasColumnName("uf").HasMaxLength(2);

            ToTable("art_cidades");
        }
    }
}