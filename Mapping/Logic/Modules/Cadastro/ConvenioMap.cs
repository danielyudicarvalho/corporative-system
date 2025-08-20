namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;
    public class ConvenioMap : EntityTypeConfiguration<Convenio>
    {
        public ConvenioMap()
        {
            ToTable("Convenio", "dbo");

            // Primary Key
            HasKey(t => t.ConvenioID);

            Property(t => t.PessoaID)
             .IsRequired();

            Property(t => t.UsuarioCadastroID)
                .IsRequired();

            Property(t => t.DataCadastro).IsRequired();

            Property(t => t.Observacao)
                .HasMaxLength(500);

            Property(t => t.Numero)
                .IsRequired()
                .HasMaxLength(30);

            HasRequired(x => x.Pessoa).WithMany().HasForeignKey(u => u.PessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(u => u.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(u => u.UsuarioAtualizacaoID);

            Ignore(x => x.Anexo);
        }
    }
}
