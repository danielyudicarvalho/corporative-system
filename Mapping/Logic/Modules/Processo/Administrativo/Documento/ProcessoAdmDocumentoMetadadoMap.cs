using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.Administrativo.Documento;

namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    public class ProcessoAdmDocumentoMetadadoMap : EntityTypeConfiguration<ProcessoAdmDocumentoMetadado>
    {
        public ProcessoAdmDocumentoMetadadoMap()
        {
            HasKey(x => x.ProcessoAdmDocumentoMetadadoID);

            ToTable("ProcessoAdmDocumentoMetadado", "dbo");


            HasRequired(x => x.Documento).WithMany(x => x.Metadados).HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.Metadado).WithMany().HasForeignKey(x=>x.MetadadoID);
        }
    }
}
