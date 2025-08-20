namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class EnqueteMap : EntityTypeConfiguration<Enquete>
    {
        public EnqueteMap()
        {
            // Primary Key
            HasKey(t => t.EnqueteID);

            // Properties
            Property(t => t.PerguntaID).IsRequired();
            Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            Property(t => t.DataInicio).IsRequired();
            Property(t => t.DataFinal).IsOptional();
            Property(t => t.Observacao).IsOptional();
            Property(t => t.EhCrea).IsRequired();
            Property(t => t.EhProfissional).IsRequired();
            Property(t => t.EhEmpresa).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();

            // Table & Column Mappings
            ToTable("Enquete");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PerguntaID).HasColumnName("PerguntaID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.EhCrea).HasColumnName("EhCrea");

            HasRequired(t => t.Pergunta).WithMany().HasForeignKey(t => t.PerguntaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
