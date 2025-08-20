using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Administracao.Notificacao;

namespace Mapping.Logic.Modules.Administracao.Notificacao
{
    public class NotificacaoLidaMap : EntityTypeConfiguration<NotificacaoLida>
    {
        public NotificacaoLidaMap()
        {
            HasKey(t => new { t.NotificacaoID, t.UsuarioID });
            // Properties

            // Table & Column Mappings
            ToTable("NotificacaoLida", "dbo");

            HasRequired(t => t.Usuario)
            .WithMany()
            .HasForeignKey(d => d.UsuarioID);

            HasRequired(t => t.Notificacao)
            .WithMany(t => t.NotificacoesLidas)
            .HasForeignKey(d => d.NotificacaoID);

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

        }
    }
}
