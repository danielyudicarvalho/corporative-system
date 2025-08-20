namespace Mapping.Logic.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class UsuarioWbsMap : EntityTypeConfiguration<UsuarioWbs>
    {
        public UsuarioWbsMap()
        {
            HasKey(t => t.UsuarioWbsID);

            Property(t => t.CpfCnpj).IsRequired().HasMaxLength(14);
            Property(t => t.ChaveAcesso).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("UsuarioWbs", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.Pessoa).WithMany(t => t.UsuarioWbs).HasForeignKey(t => t.PessoaID);
        }
    }
}