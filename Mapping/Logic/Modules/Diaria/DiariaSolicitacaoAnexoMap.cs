namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoAnexoMap : EntityTypeConfiguration<DiariaSolicitacaoAnexo>
    {
        public DiariaSolicitacaoAnexoMap()
        {
            HasKey(t => t.DiariaSolicitacaoAnexoID);

            Property(t => t.TipoAnexoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoAssinaturaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoAnexo", "dbo");

            HasRequired(t => t.Solicitacao).WithMany(t => t.Anexos).HasForeignKey(t => t.DiariaSolicitacaoID);
            HasRequired(t => t.SumarioAnexo).WithMany().HasForeignKey(t => t.SumarioAnexoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.ProcessoAdmDocumento).WithMany().HasForeignKey(t => t.ProcessoAdmDocumentoID);
            HasOptional(t => t.UsuarioDeveAssinar).WithMany().HasForeignKey(t => t.UsuarioDeveAssinarID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

            Ignore(t => t.Anexo);
        }
    }
}