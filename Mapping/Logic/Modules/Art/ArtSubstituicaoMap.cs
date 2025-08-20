namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ArtSubstituicaoMap : EntityTypeConfiguration<ArtSubstituicao>
    {
        public ArtSubstituicaoMap()
        {
            // Primary Key
            HasKey(t => t.ArtSubstituicaoID);

            // Properties
            Property(t => t.SituacaoAnaliseValorID).IsRequired();

            // Table & Column Mappings
            ToTable("ArtSubstituicao");
            Property(t => t.ArtSubstituicaoID).HasColumnName("ArtSubstituicaoID");
            Property(t => t.SituacaoAnaliseValorID).HasColumnName("SituacaoAnaliseValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioAnaliseID).HasColumnName("UsuarioAnaliseID");
            Property(t => t.DataAnalise).HasColumnName("DataAnalise");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");

            // Relationships
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAnalise).WithMany().HasForeignKey(x => x.UsuarioAnaliseID);
            HasMany(t => t.MotivosIndeferimento).WithMany(t => t.ArtSubstituicoes).Map(m =>
            {
                m.ToTable("ArtSubstituicaoMotivoIndeferimento");
                m.MapRightKey("ArtMotivoIndeferimentoSubstituicaoID");
                m.MapLeftKey("ArtSubstituicaoID");
            });
        }
    }
}