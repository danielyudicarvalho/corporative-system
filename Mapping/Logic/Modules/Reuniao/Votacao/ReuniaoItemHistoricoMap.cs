namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoItemHistoricoMap : EntityTypeConfiguration<ReuniaoItemHistorico>
    {
        public ReuniaoItemHistoricoMap()
        {
            HasKey(t => t.ReuniaoItemHistoricoID);

            Property(t => t.Resumo).IsMaxLength();
            Property(t => t.Observacao).HasMaxLength(500);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoItemHistorico", "dbo");

            HasRequired(t => t.Item).WithMany(t => t.Historicos).HasForeignKey(t => t.ReuniaoItemID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.ProcessoAdministrativo).WithMany().HasForeignKey(t => t.ProcessoAdministrativoID);
            HasOptional(t => t.Documento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.ParticipantePedidoVistas).WithMany().HasForeignKey(t => t.ReuniaoParticipantePedidoVistasID);
        }
    }
}