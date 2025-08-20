namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoRoteiroCalculoMap : EntityTypeConfiguration<DiariaSolicitacaoRoteiroCalculo>
    {
        public DiariaSolicitacaoRoteiroCalculoMap()
        {
            HasKey(t => t.DiariaSolicitacaoRoteiroCalculoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoRoteiroCalculo", "dbo");

            HasRequired(t => t.Roteiro).WithMany(t => t.Calculos).HasForeignKey(t => t.DiariaSolicitacaoRoteiroID);
            HasRequired(t => t.EspeciePagamento).WithMany().HasForeignKey(t => t.DiariaEspeciePagamentoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}