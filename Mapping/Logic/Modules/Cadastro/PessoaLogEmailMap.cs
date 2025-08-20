namespace Mapping.Logic.Modules.Cadastro
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;

    public class PessoaLogEmailMap : EntityTypeConfiguration<PessoaLogEmail>
    {
        public PessoaLogEmailMap()
        {
            // Primary Key
            HasKey(t => t.PessoaLogEmailID);

            // Properties
            Property(t => t.PessoaLogEmailID).IsRequired().HasColumnName("PessoaLogEmailID");
            Property(t => t.EmailAntigo).IsRequired().HasMaxLength(50).HasColumnName("EmailAntigo");
            Property(t => t.EmailNovo).IsRequired().HasMaxLength(50).HasColumnName("EmailNovo");
            Property(t => t.PessoaID).IsRequired().HasColumnName("PessoaID");
            Property(t => t.Chave).IsRequired().HasColumnName("Chave");
            Property(t => t.SituacaoEmailValorID).IsRequired().HasColumnName("SituacaoEmailValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired().HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).IsRequired().HasColumnName("UsuarioCadastroID");
            Property(t => t.DataConfirmacao).IsOptional().HasColumnName("DataConfirmacao");
            Property(t => t.DataAtualizacao).IsOptional().HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).IsOptional().HasColumnName("UsuarioAtualizacaoID");

            // Table & Column Mappings
            ToTable("PessoaLogEmail", "dbo");
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasRequired(t => t.Pessoa).WithMany(t => t.LogEmails).HasForeignKey(t => t.PessoaID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}