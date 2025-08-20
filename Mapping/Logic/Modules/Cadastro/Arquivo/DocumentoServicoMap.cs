namespace Mapping.Logic.Modules.Cadastro.Arquivo
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DocumentoServicoMap : EntityTypeConfiguration<DocumentoServico>
    {
        public DocumentoServicoMap()
        {
            HasKey(t => t.DocumentoServicoID);

            ToTable("DocumentoServico", "dbo");

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.Servico).WithMany(t => t.Documentos).HasForeignKey(t => t.ServicoID);
            HasRequired(t => t.Documento).WithMany(t => t.Servicos).HasForeignKey(t => t.DocumentoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}