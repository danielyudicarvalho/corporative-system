namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;

    public class ProcessoAdmDocumentoCienciaMap : EntityTypeConfiguration<ProcessoAdmDocumentoCiencia>
    {
        public ProcessoAdmDocumentoCienciaMap()
        {
            HasKey(x => x.ProcessoAdmDocumentoCienciaID);

            ToTable("ProcessoAdmDocumentoCiencia", "dbo");
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ProcessoAdmDocumento).WithMany(x => x.Ciencias).HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.AreaCadastro).WithMany().HasForeignKey(x => x.AreaCadastroID);
            HasOptional(x => x.AreaNotificada).WithMany().HasForeignKey(x => x.AreaNotificadaID);
            HasOptional(x => x.UsuarioVisto).WithMany().HasForeignKey(x => x.UsuarioVistoID);
            HasOptional(x => x.UsuarioNotificado).WithMany().HasForeignKey(x => x.UsuarioNotificadoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.EnviarEmail);
        }
    }
}