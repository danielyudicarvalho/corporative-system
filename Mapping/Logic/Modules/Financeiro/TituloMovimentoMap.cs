namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class TituloMovimentoMap : EntityTypeConfiguration<TituloMovimento>
    {
        public TituloMovimentoMap()
        {
            HasKey(t => t.TituloMovimentoID);

            Property(t => t.CaixaID).IsRequired();
            Property(t => t.TipoMovimentoTituloValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoBaixaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCredito).HasColumnName("DataMovimento");

            ToTable("TituloMovimento", "dbo");

            HasRequired(x => x.Caixa).WithMany().HasForeignKey(x => x.CaixaID);
            HasRequired(x => x.Titulo).WithMany(x => x.Movimentos).HasForeignKey(x => x.TituloID);
            HasRequired(x => x.ContaContabilCredito).WithMany().HasForeignKey(x => x.CreditoPlanoContasContabilID);
            HasRequired(x => x.ContaContabilDebito).WithMany().HasForeignKey(x => x.DebitoPlanoContasContabilID);
            HasOptional(x => x.Guia).WithMany(t => t.Movimentos).HasForeignKey(x => x.GuiaID);
            HasOptional(x => x.TituloMovimentoPai).WithMany(t => t.MovimentosFilhos).HasForeignKey(x => x.TituloMovimentoIDPai);
            HasOptional(x => x.BoletoDetalhe).WithMany().HasForeignKey(x => x.BoletoBancoBrasilDetalheID);
        }
    }
}