namespace Mapping.Logic.Modules.Tarefa
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Tarefa;
    public class ApontamentoMap : EntityTypeConfiguration<Apontamento>
    {
        public ApontamentoMap()
        {
            // Primary Key
            HasKey(t => t.ApontamentoID);

            Property(t => t.SituacaoValorAcaoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorApontamentoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            Ignore(x => x.Anexos);

            ToTable("Apontamento", "dbo");

            HasRequired(x => x.Area).WithMany().HasForeignKey(x => x.AreaID);
            HasRequired(x => x.Tarefa).WithMany(x => x.Apontamentos).HasForeignKey(x => x.TarefaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
            HasOptional(t => t.ApontamentoPai).WithMany(t => t.ApontamentosFilhos).HasForeignKey(d => d.ApontamentoPaiID);
            HasOptional(x => x.Servico).WithMany().HasForeignKey(x => x.ServicoID);
            HasOptional(x => x.ServicoAnterior).WithMany().HasForeignKey(x => x.ServicoAnteriorID);
        }
    }
}