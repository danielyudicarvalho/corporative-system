namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class LocalizacaoNaiProcessoGaleraPocoMap : EntityTypeConfiguration<LocalizacaoAIProcessoGaleraPoco>
    {
        public LocalizacaoNaiProcessoGaleraPocoMap()
        {
            // Primary Key
            this.HasKey(t => t.Codigo);

            //// Table & Column Mappings
            this.ToTable("fislocalizacao");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.Descricao).HasColumnName("descricao");
            this.Property(t => t.Sigla).HasColumnName("sigla");
            this.Property(t => t.CodigoTramite).HasColumnName("cod_tram");
        }
    }
}
