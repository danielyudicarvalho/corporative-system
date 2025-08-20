namespace Mapping.Logic.Modules.Tarefa
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Tarefa;
    public class TarefaAnotacaoMap : EntityTypeConfiguration<TarefaAnotacao>
    {
        public TarefaAnotacaoMap()
        {
            HasKey(x => x.TarefaAnotacaoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.AmbienteTesteValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("TarefaAnotacao", "dbo");

            HasRequired(x => x.Tarefa).WithMany(x => x.Anotacoes).HasForeignKey(x => x.TarefaID);
            HasRequired(x => x.UsuarioResponsavel).WithMany(t => t.TerefaAnotacoes).HasForeignKey(x => x.UsuarioResponsavelID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Versao).WithMany().HasForeignKey(x => x.VersaoID);
        }
    }
}