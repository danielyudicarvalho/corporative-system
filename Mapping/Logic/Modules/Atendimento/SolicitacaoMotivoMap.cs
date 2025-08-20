using Domain.Logic.Entities.Atendimento;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Atendimento
{
    public class SolicitacaoMotivoMap : EntityTypeConfiguration<SolicitacaoMotivo>
    {
        public SolicitacaoMotivoMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoID);

            // Properties

            // Table & Column Mappings
            ToTable("SolicitacaoMotivo");

            Property(t => t.SolicitacaoID).HasColumnName("SolicitacaoID");
            Property(t => t.Motivo).HasColumnName("Motivo").HasMaxLength(256);

            // Relationships
            HasRequired(t => t.Solicitacao).WithRequiredDependent(x => x.SolicitacaoMotivo);
        }
    }
}
