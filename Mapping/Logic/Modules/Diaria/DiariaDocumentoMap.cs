namespace Mapping.Logic.Modules.Diaria
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Diaria.Documento;
    public class DiariaDocumentoMap : EntityTypeConfiguration<DiariaDocumento>
    {
        public DiariaDocumentoMap()
        {
            HasKey(x => x.DiariaDocumentoID);

            ToTable("DiariaDocumento", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoDocumentoDiariaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.DiariaSolicitacao).WithMany(x => x.Documentos).HasForeignKey(x => x.DiariaSolicitacaoID);
            HasRequired(x => x.ProcessoAdmDocumento).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }

        
    }
}
