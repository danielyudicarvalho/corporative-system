namespace Mapping.Logic.Modules.Administracao.Notificacao
{
    using Domain.Logic.Entities.Administracao.Notificacao;
    using System.Data.Entity.ModelConfiguration;

    public class NotificacaoMap : EntityTypeConfiguration<Notificacao>
    {
        public NotificacaoMap()
        {
            HasKey(t => t.NotificacaoID);

            Property(t => t.Titulo).IsRequired().HasMaxLength(100);

            ToTable("Notificacao", "dbo");

            HasRequired(t => t.Usuario).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasMany(t => t.Perfis).WithMany().Map(m =>
            {
                m.ToTable("NotificacaoPerfil");
                m.MapLeftKey("NotificacaoID");
                m.MapRightKey("PerfilID");
            });
            HasMany(t => t.Usuarios).WithMany().Map(m =>
            {
                m.ToTable("NotificacaoUsuario");
                m.MapLeftKey("NotificacaoID");
                m.MapRightKey("UsuarioID");
            });
        }
    }
}