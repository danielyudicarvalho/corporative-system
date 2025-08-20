namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaDevolucaoValorMap : EntityTypeConfiguration<DiariaDevolucaoValor>
    {
        public DiariaDevolucaoValorMap()
        {
            HasKey(x => x.DiariaDevolucaoValorID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaDevolucaoValor", "dbo");

            HasRequired(x => x.Solicitacao).WithMany(t => t.DevolucaoDeValores).HasForeignKey(x => x.DiariaSolicitacaoID);
            HasRequired(x => x.MotivoDevolucao).WithMany().HasForeignKey(x => x.DiariaMotivoDevolucaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.PrestacaoContaAnalise).WithMany().HasForeignKey(x => x.DiariaPrestacaoContaAnaliseID);
            HasOptional(x => x.DevolucaoItemValida).WithMany().HasForeignKey(x => x.DiariaDevolucaoValorItemValidaID);
        }
    }
}