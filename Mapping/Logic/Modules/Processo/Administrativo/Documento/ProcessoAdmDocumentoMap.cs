namespace Mapping.Logic.Modules.Processo.Administrativo.Documento
{
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class ProcessoAdmDocumentoMap : EntityTypeConfiguration<ProcessoAdmDocumento>
    {
        public ProcessoAdmDocumentoMap()
        {
            HasKey(x => x.ProcessoAdmDocumentoID);

            Property(t => t.Titulo).IsRequired().HasMaxLength(250);
            Property(t => t.CodigoVerificador).IsOptional().HasMaxLength(22);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoAssinaturaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAdmDocumento", "dbo");

            HasRequired(x => x.AreaCadastro).WithMany().HasForeignKey(x => x.AreaCadastroID);
            HasRequired(x => x.Processo).WithMany(x => x.Documentos).HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.UsuarioCadastro).WithMany(x=>x.DocumentosProcessoAdm).HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Documento).WithMany().HasForeignKey(x => x.DocumentoID);
            HasOptional(x => x.ProcessoOrigem).WithMany().HasForeignKey(x => x.ProcessoAdministrativoOrigemID);
            HasOptional(x => x.SumarioAnexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioFinalizacao).WithMany().HasForeignKey(x => x.UsuarioFinalizacaoID);
            HasOptional(x => x.DocumentoOrigem).WithMany(x => x.DocumentosClonados).HasForeignKey(x => x.ProcessoAdmDocumentoOrigemID);
            HasOptional(x => x.Volume).WithMany(x => x.Documentos).HasForeignKey(x => x.ProcessoAdmVolumeID);
            Ignore(x => x.Anexo);
        }
    }
}