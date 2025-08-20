namespace Mapping.Logic.Modules.Fiscalizacao
{
    using Domain.Logic.Entities.Fiscalizacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class PenalidadeMap : EntityTypeConfiguration<Penalidade>
    {
        public PenalidadeMap()
        {
            HasKey(t => t.PenalidadeID);
            Property(t => t.Nome).HasMaxLength(200).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();
            Property(t => t.TipoCriterioCobrancaMinimoPessoaFisicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaMaximoPessoaFisicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaMinimoPessoaJuridicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaMaximoPessoaJuridicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            Property(t => t.TipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Penalidade", "dbo");

            Property(t => t.PenalidadeID).HasColumnName("PenalidadeID");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
        }
    }
}
