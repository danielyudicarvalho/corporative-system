namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RespostaMap : EntityTypeConfiguration<Resposta>
    {
        public RespostaMap()
        {
            // Primary Key
            HasKey(t => t.RespostaID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            Property(t => t.PerguntaID).IsRequired();
            Property(t => t.EhDiscursiva).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();

            // Table & Column Mappings
            ToTable("Resposta");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PerguntaID).HasColumnName("PerguntaID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.EhDiscursiva).HasColumnName("EhDiscursiva");

            HasRequired(t => t.Pergunta).WithMany(t=>t.Respostas).HasForeignKey(t => t.PerguntaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
