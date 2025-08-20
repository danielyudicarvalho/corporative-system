namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Reembolso;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaReembolsoMap : EntityTypeConfiguration<DiariaReembolso>
    {
        public DiariaReembolsoMap()
        {
            HasKey(x => x.DiariaReembolsoID);

            Property(x => x.SituacaoAnaliseValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoAutorizacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaReembolso", "dbo");

            HasRequired(x => x.Solicitacao).WithMany(t => t.Reembolsos).HasForeignKey(x => x.DiariaSolicitacaoID);
            HasRequired(x => x.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Anexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);
            HasOptional(x => x.UsuarioAnalise).WithMany().HasForeignKey(x => x.UsuarioAnaliseID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.MotivoIndeferimento).WithMany().HasForeignKey(x => x.DiariaMotivoIndeferimentoID);
            HasOptional(x => x.UsuarioAutorizador).WithMany().HasForeignKey(x => x.UsuarioAutorizadorID);
            HasOptional(x => x.Autorizador).WithMany().HasForeignKey(x => x.DiariaAutorizadorID);
            HasOptional(x => x.UsuarioInformouPagamento).WithMany().HasForeignKey(x => x.UsuarioInformouPagamentoID);
            HasOptional(x => x.AnexoPagamento).WithMany().HasForeignKey(x => x.SumarioAnexoPagamentoID);
            HasMany(t => t.MotivosRejeicao).WithMany().Map(m =>
            {
                m.ToTable("DiariaReembolsoMotivoRejeicao");
                m.MapLeftKey("DiariaReembolsoID");
                m.MapRightKey("DiariaMotivoID");
            });

            Ignore(t => t.Anexos);
            Ignore(t => t.AnexoPag);
        }
    }
}