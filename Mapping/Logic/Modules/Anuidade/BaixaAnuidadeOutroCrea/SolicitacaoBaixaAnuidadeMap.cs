using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Mapping.Logic.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeMap : EntityTypeConfiguration<SolicitacaoBaixaAnuidade>
    {
        public SolicitacaoBaixaAnuidadeMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoBaixaAnuidadeID);

            Property(t => t.ProfissionalSistemaID).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.TotalParcelas).IsRequired();
            Property(t => t.TotalParcelasPagas).IsRequired();
            Property(t => t.Justificativa).IsOptional().HasMaxLength(500);
            Property(t => t.ConselhoRegionalID).IsRequired();

            // Table & Column Mappings
            ToTable("SolicitacaoBaixaAnuidade");
            Property(t => t.SolicitacaoBaixaAnuidadeID).HasColumnName("SolicitacaoBaixaAnuidadeID");
            Property(t => t.ProfissionalSistemaID).HasColumnName("ProfissionalSistemaID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ProtocoloID).HasColumnName("ProtocoloID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.TotalParcelas).HasColumnName("TotalParcelas");
            Property(t => t.TotalParcelasPagas).HasColumnName("TotalParcelasPagas");
            Property(t => t.Justificativa).HasColumnName("Justificativa");
            Property(t => t.ConselhoRegionalID).HasColumnName("ConselhoRegionalID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships
            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.SolicitacoesBaixaAnuidade).HasForeignKey(x => x.ProfissionalSistemaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(x => x.Anexos);
            Ignore(x => x.EstaParcelada);
            Ignore(x => x.DataDoPrimeiroVencimento);
            Ignore(x => x.DataDoPagamento);
            Ignore(x => x.ParcelasJaPagas);
            Ignore(x => x.SituacaoAprovacaoValorID);
        }
    }
}