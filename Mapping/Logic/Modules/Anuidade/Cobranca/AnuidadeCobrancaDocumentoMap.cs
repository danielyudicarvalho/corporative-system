namespace Mapping.Logic.Modules.Anuidade.Cobranca
{
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeCobrancaDocumentoMap : EntityTypeConfiguration<AnuidadeCobrancaDocumento>
    {
        public AnuidadeCobrancaDocumentoMap()
        {
            HasKey(t => t.AnuidadeCobrancaDocumentoID);

            Property(t => t.TipoAssinaturaDocumentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoDocumentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeCobrancaDocumento", "dbo");

            HasRequired(t => t.AnuidadeCobranca).WithMany(t => t.Documentos).HasForeignKey(t => t.AnuidadeCobrancaID);
            HasRequired(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasRequired(t => t.UsuarioAssinatura).WithMany().HasForeignKey(t => t.UsuarioAssinaturaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(x => x.Postagem).WithMany().HasForeignKey(x=>x.ProcessoAdmPostagemID);
        }
    }
}