namespace Mapping.Logic.Modules.Cadastro.Avaliacao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.Avaliacao;

    public class AvaliacaoRespostaPessoaMap : EntityTypeConfiguration<AvaliacaoRespostaPessoa>
    {
        public AvaliacaoRespostaPessoaMap()
        {
            // Primary Key
            HasKey(t => t.AvaliacaoRespostaPessoaID);

            // Properties
            Property(t => t.AvaliacaoPessoaID).IsRequired();
            Property(t => t.PerguntaID).IsRequired();
            Property(t => t.RespostaID).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.DataAtualizacao).IsOptional();

            // Table & Column Mappings
            ToTable("AvaliacaoRespostaPessoa", "dbo");
            this.Property(t => t.AvaliacaoRespostaPessoaID).HasColumnName("AvaliacaoRespostaPessoaID");
            this.Property(t => t.AvaliacaoPessoaID).HasColumnName("AvaliacaoPessoaID");
            this.Property(t => t.PerguntaID).HasColumnName("PerguntaID");
            this.Property(t => t.RespostaID).HasColumnName("RespostaID");
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            this.Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            HasRequired(x => x.AvaliacaoPessoaPar).WithMany(x => x.RespostasPares).HasForeignKey(x => x.AvaliacaoPessoaID);
            HasRequired(x => x.Pergunta).WithMany().HasForeignKey(x => x.PerguntaID);
            HasRequired(x => x.Resposta).WithMany().HasForeignKey(x => x.RespostaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
