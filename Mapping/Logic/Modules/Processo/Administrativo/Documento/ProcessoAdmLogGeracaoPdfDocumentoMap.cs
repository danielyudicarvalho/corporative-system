namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;

    public class ProcessoAdmLogGeracaoPdfDocumentoMap : EntityTypeConfiguration<ProcessoAdmLogGeracaoPdfDocumento>
    {
        public ProcessoAdmLogGeracaoPdfDocumentoMap()
        {
            HasKey(x => x.ProcessoAdmLogGeracaoPdfDocumentoID);

            ToTable("ProcessoAdmLogGeracaoPdfDocumento", "dbo");

            HasRequired(x => x.ProcessoAdmLogGeracaoPdf).WithMany(x => x.Documentos).HasForeignKey(x => x.ProcessoAdmLogGeracaoPdfID);
            HasRequired(x => x.ProcessoAdmDocumento).WithMany(x => x.LogsGeracaoPdf).HasForeignKey(x => x.ProcessoAdmDocumentoID);
        }
    }
}