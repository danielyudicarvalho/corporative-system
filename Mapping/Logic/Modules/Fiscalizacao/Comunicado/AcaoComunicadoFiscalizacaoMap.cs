using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Mapping.Logic.Modules.Fiscalizacao.Comunicado
{
    public class AcaoComunicadoFiscalizacaoMap : EntityTypeConfiguration<AcaoComunicadoFiscalizacao>
    {
        public AcaoComunicadoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.AcaoComunicadoFiscalizacaoID);
            Property(t => t.Descricao).HasMaxLength(256);
            Property(t => t.PrazoNovaAcao);
            Property(t => t.NovaAcao).HasMaxLength(256);

            // Table & Column Mappings
            ToTable("AcaoComunicadoFiscalizacao");
            Property(t => t.AcaoComunicadoFiscalizacaoID).HasColumnName("AcaoComunicadoFiscalizacaoID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.PrazoNovaAcao).HasColumnName("PrazoNovaAcao");
            Property(t => t.NovaAcao).HasColumnName("NovaAcao");

        }
    }
}
