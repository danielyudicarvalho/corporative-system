namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ArtMotivoIndeferimentoSubstituicaoMap : EntityTypeConfiguration<ArtMotivoIndeferimentoSubstituicao>
    {
        public ArtMotivoIndeferimentoSubstituicaoMap()
        {
            // Primary Key
            HasKey(t => t.ArtMotivoIndeferimentoSubstituicaoID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            Property(t => t.SituacaoValorID).IsRequired();

            // Table & Column Mappings
            ToTable("ArtMotivoIndeferimentoSubstituicao");
            Property(t => t.ArtMotivoIndeferimentoSubstituicaoID).HasColumnName("ArtMotivoIndeferimentoSubstituicaoID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}