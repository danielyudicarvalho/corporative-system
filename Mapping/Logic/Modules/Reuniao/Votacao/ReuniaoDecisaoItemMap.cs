namespace Mapping.Logic.Modules.Reuniao.Votacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Reuniao.Votacao;
    public class ReuniaoDecisaoItemMap : EntityTypeConfiguration<ReuniaoDecisaoItem>
    {
        public ReuniaoDecisaoItemMap()
        {
            HasKey(x => x.ReuniaoDecisaoItemID);

            ToTable("ReuniaoDecisaoItem", "dbo");

            Property(x => x.SituacaoDecisaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);


            HasRequired(t => t.Item).WithMany(t=>t.Decisoes).HasForeignKey(t => t.ReuniaoVotacaoItemID);

            HasRequired(t => t.Assinador).WithMany().HasForeignKey(t => t.ReuniaoVotacaoParticipanteAssinadorID);
            HasOptional(t => t.Motivo).WithMany().HasForeignKey(t => t.ProcessoMotivoID);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.DocumentoDecisao).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoDecisaoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);


        }
    }
}
