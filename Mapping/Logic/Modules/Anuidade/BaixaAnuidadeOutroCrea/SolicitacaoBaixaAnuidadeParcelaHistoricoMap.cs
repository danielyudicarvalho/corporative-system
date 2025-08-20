using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Mapping.Logic.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeParcelaHistoricoMap : EntityTypeConfiguration<SolicitacaoBaixaAnuidadeParcelaHistorico>
    {
        public SolicitacaoBaixaAnuidadeParcelaHistoricoMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoBaixaAnuidadeParcelaHistoricoID);

            Property(t => t.Justificativa).IsOptional().HasMaxLength(500);

            // Table & Column Mappings
            ToTable("SolicitacaoBaixaAnuidadeParcelaHistorico");
            Property(t => t.SolicitacaoBaixaAnuidadeParcelaHistoricoID).HasColumnName("SolicitacaoBaixaAnuidadeParcelaHistoricoID");
            Property(t => t.SolicitacaoBaixaAnuidadeParcelaID).HasColumnName("SolicitacaoBaixaAnuidadeParcelaID");
            Property(t => t.Justificativa).HasColumnName("Justificativa");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoAprovacaoValorID).HasColumnName("SituacaoAprovacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");

            // Relationships
            HasRequired(x => x.SolicitacaoBaixaAnuidadeParcela).WithMany(t => t.Historico).HasForeignKey(x => x.SolicitacaoBaixaAnuidadeParcelaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}