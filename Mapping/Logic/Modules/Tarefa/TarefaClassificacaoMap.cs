namespace Mapping.Logic.Modules.Tarefa
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Tarefa;
    public class TarefaClassificacaoMap : EntityTypeConfiguration<TarefaClassificacao>
    {
        public TarefaClassificacaoMap()
        {
            ToTable("TarefaClassificacao", "dbo");

            HasKey(x => x.TarefaClassificacaoID);


            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TarefaTipoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Tarefa).WithMany(x => x.Classificacoes).HasForeignKey(x => x.TarefaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.UsuarioResponsavel).WithMany(x => x.TerefaClassificacoes).HasForeignKey(x => x.UsuarioResponsavelID);
        }
    }
}
