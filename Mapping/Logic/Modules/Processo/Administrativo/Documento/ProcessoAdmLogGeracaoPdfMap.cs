namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;

    public class ProcessoAdmLogGeracaoPdfMap : EntityTypeConfiguration<ProcessoAdmLogGeracaoPdf>
    {
        public ProcessoAdmLogGeracaoPdfMap()
        {
            HasKey(x => x.ProcessoAdmLogGeracaoPdfID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAdmLogGeracaoPdf", "dbo");

            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
        }
    }
}