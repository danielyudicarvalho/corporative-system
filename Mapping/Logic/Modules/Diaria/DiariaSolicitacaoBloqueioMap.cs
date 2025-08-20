namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoBloqueioMap : EntityTypeConfiguration<DiariaSolicitacaoBloqueio>
    {
        public DiariaSolicitacaoBloqueioMap()
        {
            HasKey(x => x.DiariaSolicitacaoBloqueioID);

            Property(x => x.MotivoBloqueioValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoBloqueio", "dbo");

            HasRequired(x => x.Solicitacao).WithMany(t => t.Bloqueios).HasForeignKey(x => x.DiariaSolicitacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}