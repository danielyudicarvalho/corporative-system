namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIRecursoMap : EntityTypeConfiguration<ProcessoAIRecurso>
    {
        public ProcessoAIRecursoMap()
        {
            HasKey(t => t.ProcessoAIRecursoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIRecurso", "dbo");

            HasRequired(t => t.DefesaRecurso).WithMany(t => t.RecursosProcessoAutoInfracao).HasForeignKey(t => t.DefesaRecursoID);
            HasRequired(t => t.ProcessoAutoInfracao).WithMany(t => t.Recursos).HasForeignKey(t => t.ProcessoAutoInfracaoID);
            HasRequired(t => t.ProcessoAIInstanciaJulgadora).WithMany().HasForeignKey(t => t.ProcessoAIInstanciaJulgadoraID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}