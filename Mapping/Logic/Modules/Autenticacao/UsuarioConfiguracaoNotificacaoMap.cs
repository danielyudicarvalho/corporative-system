namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class UsuarioConfiguracaoNotificacaoMap : EntityTypeConfiguration<UsuarioConfiguracaoNotificacao>
    {
        public UsuarioConfiguracaoNotificacaoMap()
        {
            HasKey(t => t.UsuarioConfiguracaoNotificacaoID);

            Property(t => t.TipoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("UsuarioConfiguracaoNotificacao", "dbo");

            HasRequired(t => t.Usuario).WithMany(t => t.ConfiguracoesNotificacao).HasForeignKey(d => d.UsuarioID);
        }
    }
}