namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ChavePixMap : EntityTypeConfiguration<ChavePix>
    {
        public ChavePixMap()
        {
            HasKey(t => t.ChavePixID);

            Property(t => t.TipoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Chave).IsRequired().HasMaxLength(36);

            ToTable("ChavePix", "dbo");

            HasRequired(t => t.Pessoa).WithMany(t => t.ChavesPix).HasForeignKey(t => t.PessoaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}