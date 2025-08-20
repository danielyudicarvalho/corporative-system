using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Mapping.Logic.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeParcelaMap : EntityTypeConfiguration<SolicitacaoBaixaAnuidadeParcela>
    {
        public SolicitacaoBaixaAnuidadeParcelaMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoBaixaAnuidadeParcelaID);

            Property(t => t.SolicitacaoBaixaAnuidadeID).IsRequired();
            Property(t => t.DataVencimento).IsRequired();
            Property(t => t.NumeroParcela).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();

            // Table & Column Mappings
            ToTable("SolicitacaoBaixaAnuidadeParcela");
            Property(t => t.SolicitacaoBaixaAnuidadeParcelaID).HasColumnName("SolicitacaoBaixaAnuidadeParcelaID");
            Property(t => t.SolicitacaoBaixaAnuidadeID).HasColumnName("SolicitacaoBaixaAnuidadeID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoAprovacaoValorID).HasColumnName("SituacaoAprovacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataPagamento).HasColumnName("DataPagamento");
            Property(t => t.DataVencimento).HasColumnName("DataVencimento");
            Property(t => t.NumeroParcela).HasColumnName("NumeroParcela");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasRequired(x => x.SolicitacaoBaixaAnuidade).WithMany(t => t.Parcelas).HasForeignKey(x => x.SolicitacaoBaixaAnuidadeID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}