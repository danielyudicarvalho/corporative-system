namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.Data.Entity.ModelConfiguration;

    public class ArquivoRetornoTituloMovimentoMap : EntityTypeConfiguration<ArquivoRetornoTituloMovimento>
    {
        public ArquivoRetornoTituloMovimentoMap()
        {
            // Primary Key
            HasKey(t => new { t.ArquivoRetornoID, t.TituloMovimentoID });

            // Table & Column Mappings
            ToTable("ArquivoRetornoTituloMovimento");
            Property(t => t.ArquivoRetornoID).HasColumnName("ArquivoRetornoID");
            Property(t => t.TituloMovimentoID).HasColumnName("TituloMovimentoID");

            HasRequired(t => t.ArquivoRetorno).WithMany(t => t.Movimentos).HasForeignKey(t => t.ArquivoRetornoID);
            HasRequired(t => t.TituloMovimento).WithMany(t => t.ArquivosRetorno).HasForeignKey(t => t.TituloMovimentoID);
        }
    }
}