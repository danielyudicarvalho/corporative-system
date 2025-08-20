namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ArtEntidadeSistemaLegadoMap : EntityTypeConfiguration<ArtEntidadeSistemaLegado>
    {
        public ArtEntidadeSistemaLegadoMap()
        {
            HasKey(t => t.Sequencia);

            Property(t => t.Sequencia).HasColumnName("sequencia");
            Property(t => t.Descricao).HasColumnName("descricao").HasMaxLength(100);

            ToTable("artentidade");
        }
    }
}