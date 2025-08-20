namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro;
    public class TelefoneMap : EntityTypeConfiguration<Telefone>
    {
        public TelefoneMap()
        {
            // Primary Key
            HasKey(t => t.TelefoneID);

            // Properties
            Property(t => t.DDD)
                .IsRequired()
                .IsFixedLength()
                .HasMaxLength(2);

            Property(t => t.Numero)
                .IsRequired()
                .IsFixedLength()
                .HasMaxLength(9);

            Property(t => t.Contato)
                .HasMaxLength(80);

            // Table & Column Mappings
            ToTable("Telefone");
            Property(t => t.TelefoneID).HasColumnName("TelefoneID");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.TipoTelefoneValorID).HasColumnName("TipoTelefoneValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DDD).HasColumnName("DDD");
            Property(t => t.Numero).HasColumnName("Numero");
            Property(t => t.OperadoraValorID).HasColumnName("OperadoraValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Contato).HasColumnName("Contato");

            HasRequired(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);

            // Relationships
            HasOptional(t => t.Pessoa)
                .WithMany(t => t.Telefones)
                .HasForeignKey(d => d.PessoaID);
           

        }
    }
}
