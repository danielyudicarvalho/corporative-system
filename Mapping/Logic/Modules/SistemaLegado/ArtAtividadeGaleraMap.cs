namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ArtAtividadeGaleraMap : EntityTypeConfiguration<ArtAtividadeGaleraPoco>
    {
        public ArtAtividadeGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Codigo);

            //// Table & Column Mappings
            this.ToTable("artweb_atividades");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.CodigoArt).HasColumnName("codart");
            this.Property(t => t.ObjetoCodigo).HasColumnName("objeto");
            this.Property(t => t.NivelCodigo).HasColumnName("nivel");
            this.Property(t => t.ClassificacaoCodigo).HasColumnName("classificacao");
            this.Property(t => t.Quantidade).HasColumnName("qtde");
            this.Property(t => t.UnidadeCodigo).HasColumnName("unidade");
        }
    }
}
