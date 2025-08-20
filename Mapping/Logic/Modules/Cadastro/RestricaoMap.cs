namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;
    public class RestricaoMap : EntityTypeConfiguration<Restricao>
    {
        public RestricaoMap()
        {
            ToTable("Restricao", "dbo");

            // Primary Key
            HasKey(t => t.RestricaoID);
            Property(t => t.SituacaoValorID).IsRequired().HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PessoaID);
            Property(t => t.NumeroDocumento).IsRequired().HasMaxLength(156);
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.DataInicio).IsRequired();
            Property(t => t.Observacao).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();

            Property(t => t.TituloProfissionalID).IsOptional();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();
            Property(t => t.DataFinal).IsOptional();

            // Relationships

            HasOptional(t => t.Pessoa)
            .WithMany(x => x.Restricoes)
            .HasForeignKey(d => d.PessoaID);

            HasRequired(t => t.UsuarioCadastro)
               .WithMany()
               .HasForeignKey(d => d.UsuarioCadastroID);

            HasOptional(t => t.TituloProfissional)
             .WithMany(x=>x.Restricoes)
             .HasForeignKey(d => d.TituloProfissionalID);

            HasOptional(t => t.UsuarioAtualizacao)
                .WithMany()
                .HasForeignKey(d => d.UsuarioAtualizacaoID);

            HasMany(t => t.Tipos).WithMany().Map(m =>
            {
                m.ToTable("RestricaoTipoValor");
                m.MapLeftKey("RestricaoID");
                m.MapRightKey("TipoRestricaoValorID");
            });


            Ignore(x => x.Anexo);
        }
    }
}
