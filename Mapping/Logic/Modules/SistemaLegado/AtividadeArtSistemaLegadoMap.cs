namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class AtividadeArtSistemaLegadoMap : EntityTypeConfiguration<AtividadeArtSistemaLegado>
    {
        public AtividadeArtSistemaLegadoMap()
        {
            HasKey(t => t.Codigo);

            ToTable("artatividade");
        }
    }
}