namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIRecursoDocumentoMap : EntityTypeConfiguration<ProcessoAIRecursoDocumento>
    {
        public ProcessoAIRecursoDocumentoMap()
        {
            HasKey(t => t.ProcessoAIRecursoDocumentoID);

            ToTable("ProcessoAIRecursoDocumento", "dbo");

            HasRequired(t => t.ProcessoAIRecurso).WithMany(t => t.Documentos).HasForeignKey(t => t.ProcessoAIRecursoID);
            HasRequired(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}