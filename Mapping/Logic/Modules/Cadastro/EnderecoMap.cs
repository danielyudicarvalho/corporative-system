namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro;
    public class EnderecoMap : EntityTypeConfiguration<Endereco>
    {
        public EnderecoMap()
        {
            // Primary Key
            HasKey(t => t.EnderecoID);

            // Properties
            Property(t => t.Logradouro).HasMaxLength(200);
            Property(t => t.Numero).HasMaxLength(20);
            Property(t => t.Cep).IsRequired().HasMaxLength(10);
            Property(t => t.Bairro).HasMaxLength(200);
            Property(t => t.Complemento).HasMaxLength(80);
            Property(t => t.PaisID);
            Property(t => t.MunicipioID).IsRequired();
            Property(t => t.CaixaPostal).HasMaxLength(10);

            // Table & Column Mappings
            ToTable("Endereco");
            Property(t => t.EnderecoID).HasColumnName("EnderecoID");
            Property(t => t.TipoEnderecoValorID).HasColumnName("TipoEnderecoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            //this.Property(t => t.FichaVisitaID).HasColumnName("FichaVisitaID");
            Property(t => t.Logradouro).HasColumnName("Logradouro");
            Property(t => t.Numero).HasColumnName("Numero");
            Property(t => t.Cep).HasColumnName("Cep");
            Property(t => t.PaisID).HasColumnName("PaisID");
            Property(t => t.Bairro).HasColumnName("Bairro");
            Property(t => t.MunicipioID).HasColumnName("MunicipioID");
            Property(t => t.Complemento).HasColumnName("Complemento");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.CaixaPostal).HasColumnName("CaixaPostal");

            // Relationships
            HasRequired(t => t.Municipio).WithMany(t => t.Enderecos).HasForeignKey(d => d.MunicipioID);
            HasOptional(t => t.Pais).WithMany().HasForeignKey(d => d.PaisID);
            HasOptional(t => t.Pessoa).WithMany(t => t.Enderecos).HasForeignKey(d => d.PessoaID);
            HasRequired(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
        }
    }
}
