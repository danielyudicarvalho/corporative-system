namespace Mapping.Logic.Modules.Administracao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Administracao;

    public class ConfiguracaoSistemaMap : EntityTypeConfiguration<ConfiguracaoSistema>
    {
        public ConfiguracaoSistemaMap()
        {
            // Primary Key
            HasKey(t => t.ConfiguracaoSistemaID);

            // Table & Column Mappings
            ToTable("ConfiguracaoSistema");
            Property(t => t.TipoPublicacao).HasColumnName("TipoPublicacao").HasMaxLength(50);
            Property(t => t.VersaoPublicacao).HasColumnName("VersaoPublicacao").HasMaxLength(20);
            Property(t => t.DataPublicacao).HasColumnName("DataPublicacao").HasMaxLength(20);
            Property(t => t.EnderecoDaAplicacao).HasColumnName("EnderecoDaAplicacao").HasMaxLength(50);
            Property(t => t.NomeDoSistema).HasColumnName("NomeDoSistema").HasMaxLength(50);
            Property(t => t.EmailDeSuporte).HasColumnName("EmailDeSuporte").HasMaxLength(50);
            Property(t => t.TelefoneDeSuporte).HasColumnName("TelefoneDeSuporte").HasMaxLength(20);
            Property(t => t.EmailDoSistema).HasColumnName("EmailDoSistema").HasMaxLength(50);
            Property(t => t.SenhaEmailDoSistema).HasColumnName("SenhaEmailDoSistema").HasMaxLength(50);
            Property(t => t.SmtpHost).HasColumnName("SmtpHost").HasMaxLength(20);
            Property(t => t.SmtpPorta).HasColumnName("SmtpPorta").HasMaxLength(5);
            Property(t => t.GabaritoEmailNovoUsuario).HasColumnName("GabaritoEmailNovoUsuario").HasMaxLength(200);
            Property(t => t.GabaritoEmailCadastroUsuario).HasColumnName("GabaritoEmailCadastroUsuario").HasMaxLength(200);
            Property(t => t.GabaritoEmailRelembrarSenha).HasColumnName("GabaritoEmailRelembrarSenha").HasMaxLength(200);
            Property(t => t.GabaritoEmailAlteracaoSenha).HasColumnName("GabaritoEmailAlteracaoSenha").HasMaxLength(200);
            Property(t => t.GabaritoEmailArtVinculada).HasColumnName("GabaritoEmailArtVinculada").HasMaxLength(200);
            Property(t => t.GabaritoEmailContato).HasColumnName("GabaritoEmailContato").HasMaxLength(200);
            Property(t => t.GabaritoEmailManifesto).HasColumnName("GabaritoEmailManifesto").HasMaxLength(200);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}