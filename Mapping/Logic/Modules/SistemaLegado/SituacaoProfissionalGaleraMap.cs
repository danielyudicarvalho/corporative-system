namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class SituacaoProfissionalGaleraMap : EntityTypeConfiguration<SituacaoResponsavelGaleraPoco>
    {
        public SituacaoProfissionalGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Codigo);

            //// Table & Column Mappings
            this.ToTable("ddono001_situacoes");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.Descricao).HasColumnName("descricao");
        }
    }
}
