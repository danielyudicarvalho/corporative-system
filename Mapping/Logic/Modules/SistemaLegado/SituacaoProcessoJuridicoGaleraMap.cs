namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class SituacaoProcessoJuridicoGaleraMap : EntityTypeConfiguration<SituacaoProcessoJuridicoGaleraPoco>
    {
        public SituacaoProcessoJuridicoGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Codigo);

            //// Table & Column Mappings
            this.ToTable("jur_tbsit");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.Descricao).HasColumnName("descricao");
        }
    }
}
