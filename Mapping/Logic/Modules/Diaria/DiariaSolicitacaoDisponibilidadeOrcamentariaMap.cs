namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoDisponibilidadeOrcamentariaMap : EntityTypeConfiguration<DiariaSolicitacaoDisponibilidadeOrcamentaria>
    {
        public DiariaSolicitacaoDisponibilidadeOrcamentariaMap()
        {
            HasKey(t => t.DiariaSolicitacaoDisponibilidadeOrcamentariaID);

            Property(t => t.Observacao).IsOptional();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoDisponibilidadeOrcamentaria", "dbo");

            HasRequired(t => t.Solicitacao).WithMany(t => t.DisponibilidadesOrcamentarias).HasForeignKey(t => t.DiariaSolicitacaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasRequired(t => t.SolicitacaoAnexo).WithMany().HasForeignKey(t => t.DiariaSolicitacaoAnexoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.DiariaMotivoRejeicao).WithMany().HasForeignKey(t => t.DiariaMotivoRejeicaoID);
        }
    }
}