namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class PerguntaMap : EntityTypeConfiguration<Pergunta>
    {
        public PerguntaMap()
        {
            // Primary Key
            HasKey(t => t.PerguntaID);

            // Properties
            Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            Property(t => t.EhObrigatoria).IsRequired();
            Property(t => t.EhMultiplaEscolha).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();

            // Table & Column Mappings
            ToTable("Pergunta");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.EhObrigatoria).HasColumnName("EhObrigatoria");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.EhMultiplaEscolha).HasColumnName("EhMultiplaEscolha");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}
