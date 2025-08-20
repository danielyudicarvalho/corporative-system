namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIProcessoAdmDocumentoMap : EntityTypeConfiguration<ProcessoAIProcessoAdmDocumento>
    {
        public ProcessoAIProcessoAdmDocumentoMap()
        {
            HasKey(x => x.ProcessoAIProcessoAdmDocumentoID);

            ToTable("ProcessoAIProcessoAdmDocumento", "dbo");

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ProcessoAutoInfracao).WithMany(x => x.Documentos).HasForeignKey(x => x.ProcessoAutoInfracaoID);
            HasRequired(x => x.ProcessoAdmDocumento).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}