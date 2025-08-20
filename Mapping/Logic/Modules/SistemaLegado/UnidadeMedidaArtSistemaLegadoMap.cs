namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class UnidadeMedidaArtSistemaLegadoMap : EntityTypeConfiguration<UnidadeMedidaArtSistemaLegado>
    {
        public UnidadeMedidaArtSistemaLegadoMap()
        {
            HasKey(t => t.Codigo);

            Property(t => t.Descricao).HasMaxLength(50);

            ToTable("artunidade");
        }
    }
}