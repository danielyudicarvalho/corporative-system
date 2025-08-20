namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo;
    public class ProcessoAdmHistoricoDocumentoMap : EntityTypeConfiguration<ProcessoAdmHistoricoDocumento>
    {
        public ProcessoAdmHistoricoDocumentoMap()
        {
            ToTable("ProcessoAdmHistoricoDocumento", "dbo");

            HasKey(x => x.ProcessoAdmHistoricoDocumentoID);

            HasRequired(x => x.Historico).WithMany(x => x.HistoricoDocumentos)
                .HasForeignKey(x => x.ProcessoAdmHistoricoID);

            HasRequired(x => x.Documento).WithMany(x=>x.HistoricoDocumentos).HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.DocumentoAnexado).WithMany(x=>x.HistoricoDocumentosAnexados).HasForeignKey(x => x.ProcessoAdmDocumentoAnexadoID);
        }
    }
}
