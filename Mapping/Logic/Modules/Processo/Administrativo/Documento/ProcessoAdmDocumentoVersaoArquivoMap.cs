using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Processo.Administrativo.Documento;

namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    public class ProcessoAdmDocumentoVersaoArquivoMap : EntityTypeConfiguration<ProcessoAdmDocumentoVersaoArquivo>
    {
        public ProcessoAdmDocumentoVersaoArquivoMap()
        {
            HasKey(x => x.ProcessoAdmDocumentoVersaoArquivoID);

            ToTable("ProcessoAdmDocumentoVersaoArquivo", "dbo");

            HasRequired(x => x.Documento).WithMany(x=>x.VersaoArquivos).HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.SumarioAnexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);
            HasOptional(x => x.ControleAssinatura).WithMany().HasForeignKey(x => x.ProcessoAdmControleAssinaturaID);
        }
    }
}
