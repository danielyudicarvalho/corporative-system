namespace Mapping.Logic.Modules.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GeDocMap : EntityTypeConfiguration<GeDoc>
    {
        public GeDocMap()
        {
            HasKey(x => x.GeDocID);

            Property(x => x.Descricao).IsRequired().HasMaxLength(200);
            Property(x => x.UltimaAcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GeDoc", "dbo");

            HasOptional(x => x.DocumentoSubstituto).WithMany().HasForeignKey(x => x.GeDocSubstitutoID);
            HasOptional(x => x.DocumentoSubstituido).WithMany().HasForeignKey(x => x.GeDocSubstituidoID);
            HasRequired(x => x.Area).WithMany(x => x.GeDocs).HasForeignKey(x => x.AreaID);
            HasRequired(x => x.Servico).WithMany(x => x.GeDocs).HasForeignKey(x => x.ServicoID);
            HasOptional(x => x.DocumentoOriginal).WithMany().HasForeignKey(x => x.SumarioAnexoOriginalID);
            HasOptional(x => x.DocumentoVisualizacao).WithMany().HasForeignKey(x => x.SumarioAnexoVisualizacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.AnexoOriginal);
            Ignore(t => t.AnexoVisualizacao);
        }
    }
}