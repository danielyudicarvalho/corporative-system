namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ClassificacaoArtWebSistemaLegadoMap : EntityTypeConfiguration<ClassificacaoArtWebSistemaLegado>
    {
        public ClassificacaoArtWebSistemaLegadoMap()
        {
            HasKey(t => t.CodigoClassificacao);

            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.CodigoClassificacao).HasColumnName("cod_clas").HasMaxLength(5);
            Property(t => t.Descricao).HasColumnName("descricao").HasMaxLength(150);

            ToTable("artw_tbclas");
        }
    }
}