namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class UsuarioWbsUrlMap : EntityTypeConfiguration<UsuarioWbsUrl>
    {
        public UsuarioWbsUrlMap()
        {
            HasKey(t => t.UsuarioWbsUrlID);

            Property(t => t.Url).IsRequired().HasMaxLength(150);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("UsuarioWbsUrl", "dbo");

            HasRequired(t => t.UsuarioWbs).WithMany(t => t.Urls).HasForeignKey(t => t.UsuarioWbsID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}