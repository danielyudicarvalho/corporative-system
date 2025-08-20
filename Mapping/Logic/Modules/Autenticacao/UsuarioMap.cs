namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class UsuarioMap : EntityTypeConfiguration<Usuario>
    {
        public UsuarioMap()
        {
            HasKey(t => t.UsuarioID);

            Property(t => t.Email).HasMaxLength(80);
            Property(t => t.Senha).HasMaxLength(80);
            Property(t => t.SituacaoSenhaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoUsuarioID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Usuario", "dbo");
            Ignore(t => t.NovaSenhaGerada);
            HasRequired(t => t.PessoaFisica).WithMany(t => t.Usuarios).HasForeignKey(d => d.PessoaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.SumarioAnexo).WithMany().HasForeignKey(t => t.SumarioAnexoID);
            HasOptional(t => t.UltimaSolicitacaoRedefinicaoDeSenha).WithMany().HasForeignKey(t => t.UltimoUsuarioHistoricoRedefinirSenhaID);
        }
    }
}