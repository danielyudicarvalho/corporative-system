namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro;

    public class PessoaMap : EntityTypeConfiguration<Pessoa>
    {
        public PessoaMap()
        {
            // Primary Key
            HasKey(t => t.PessoaID);

            // Properties
            Property(t => t.Nome).IsRequired().HasMaxLength(200);
            Property(t => t.CpfCnpj).IsRequired().HasMaxLength(14);
            Property(t => t.Email).HasMaxLength(100);
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("Pessoa");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.CpfCnpj).HasColumnName("CpfCnpj");
            Property(t => t.Email).HasColumnName("Email");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");


            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(x => x.NovoEmail);

        }
    }
}