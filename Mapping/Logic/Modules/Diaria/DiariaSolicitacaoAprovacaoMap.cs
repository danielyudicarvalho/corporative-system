namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoAprovacaoMap : EntityTypeConfiguration<DiariaSolicitacaoAprovacao>
    {
        public DiariaSolicitacaoAprovacaoMap()
        {
            HasKey(t => t.DiariaSolicitacaoAprovacaoID);

            Property(t => t.SituacaoDecisaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoAprovacao", "dbo");

            HasRequired(t => t.Solicitacao).WithMany(t => t.Aprovacoes).HasForeignKey(t => t.DiariaSolicitacaoID);
            HasRequired(t => t.Aprovador).WithMany().HasForeignKey(t => t.DiariaAlcadaAprovacaoAprovadorID);
            HasRequired(t => t.UsuarioDecisao).WithMany().HasForeignKey(t => t.UsuarioDecisaoID);
            HasOptional(t => t.MotivoRejeicao).WithMany().HasForeignKey(t => t.DiariaMotivoRejeicaoID);
        }
    }
}