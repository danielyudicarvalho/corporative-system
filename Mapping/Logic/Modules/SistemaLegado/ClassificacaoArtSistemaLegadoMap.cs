namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ClassificacaoArtSistemaLegadoMap : EntityTypeConfiguration<ClassificacaoArtSistemaLegado>
    {
        public ClassificacaoArtSistemaLegadoMap()
        {
            HasKey(t => t.Codigo);

            Property(t => t.Codigo).HasMaxLength(5);
            Property(t => t.Descricao).HasMaxLength(255);

            ToTable("artclassificacao");
        }
    }
}