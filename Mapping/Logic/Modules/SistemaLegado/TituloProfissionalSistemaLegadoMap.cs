namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class TituloProfissionalSistemaLegadoMap : EntityTypeConfiguration<TituloProfissionalSistemaLegado>
    {
        public TituloProfissionalSistemaLegadoMap()
        {
            HasKey(t => t.Codigo);

            Property(t => t.Codigo).HasColumnName("Codigo");
            Property(t => t.Descricao).HasColumnName("Titulo");

            ToTable("arttitulo");
        }
    }
}