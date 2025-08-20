namespace Mapping.Logic.Modules.Anuidade
{
    using Domain.Logic.Entities.Anuidade;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeProfissionalMap : EntityTypeConfiguration<AnuidadeProfissional>
    {
        public AnuidadeProfissionalMap()
        {
            // Primary Key
            HasKey(t => t.AnuidadeProfissionalID);

            // Table & Column Mappings
            ToTable("AnuidadeProfissional");
            Property(t => t.AnuidadeProfissionalID).HasColumnName("AnuidadeProfissionalID");
            Property(t => t.ProfissionalSistemaID).HasColumnName("ProfissionalSistemaID");
            Property(t => t.Ano).HasColumnName("Ano");
            Property(t => t.DataPagamento).HasColumnName("DataPagamento");
            Property(t => t.TipoCriterioCobrancaID).HasColumnName("TipoCriterioCobrancaID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.EhParcelamento).HasColumnName("EhParcelamento");
            Property(t => t.TotalParcelas).HasColumnName("TotalParcelas");
            Property(t => t.TotalParcelasPagas).HasColumnName("TotalParcelasPagas");
            Property(t => t.TituloID).HasColumnName("TituloID");
            Property(t => t.DataEnvioRecebimento).HasColumnName("DataEnvioRecebimento");
            Property(t => t.SituacaoEnvioRecebimentoValorID).HasColumnName("SituacaoEnvioRecebimentoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoPagamentoValorID).HasColumnName("SituacaoPagamentoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.CodigoCreaPagamento).HasColumnName("CodigoCreaPagamento").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.TipoAnuidadeValorID).HasColumnName("TipoAnuidadeValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships
            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.AnuidadesProfissional).HasForeignKey(x => x.ProfissionalSistemaID);
            HasOptional(x => x.Titulo).WithMany(t => t.AnuidadesProfissional).HasForeignKey(x => x.TituloID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}