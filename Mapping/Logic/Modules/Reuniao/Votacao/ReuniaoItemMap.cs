namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReuniaoItemMap : EntityTypeConfiguration<ReuniaoItem>
    {
        public ReuniaoItemMap()
        {
            HasKey(t => t.ReuniaoItemID);

            Property(t => t.Resumo).IsMaxLength().IsRequired();
            Property(t => t.OrdemCompleta).IsRequired().HasMaxLength(20);
            Property(t => t.Observacao).HasMaxLength(500);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReuniaoItem", "dbo");

            HasRequired(t => t.Reuniao).WithMany(t => t.Itens).HasForeignKey(t => t.ReuniaoID);
            HasOptional(t => t.ItemPai).WithMany(t => t.Filhos).HasForeignKey(t => t.ReuniaoItemPaiID);
            HasOptional(t => t.ItemPauta).WithMany(t => t.ItensReuniao).HasForeignKey(t => t.ReuniaoPautaItemID);
            HasOptional(t => t.Julgamento).WithMany().HasForeignKey(t => t.ProcessoAIJulgamentoID);
            HasOptional(t => t.ProcessoAtendimento).WithMany(t=>t.ItensReuniao).HasForeignKey(t => t.ProcessoAtendimentoID);
            HasOptional(t => t.ProcessoAdministrativo).WithMany().HasForeignKey(t => t.ProcessoAdministrativoID);
            HasOptional(t => t.Documento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.ParticipantePedidoVistas).WithMany(t => t.ItensVistas).HasForeignKey(t => t.ReuniaoParticipantePedidoVistasID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}