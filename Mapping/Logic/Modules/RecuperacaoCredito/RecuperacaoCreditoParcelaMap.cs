namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RecuperacaoCreditoParcelaMap : EntityTypeConfiguration<RecuperacaoCreditoParcela>
    {
        public RecuperacaoCreditoParcelaMap()
        {
            HasKey(x => x.RecuperacaoCreditoParcelaID);

            Property(t => t.TipoParcelaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoBaixaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCreditoParcela", "dbo");

            HasRequired(t => t.RecuperacaoCredito).WithMany(t => t.Parcelas).HasForeignKey(t => t.RecuperacaoCreditoID);
            HasOptional(t => t.Boleto).WithMany().HasForeignKey(t => t.BoletoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.UsuarioBaixaManual).WithMany().HasForeignKey(t => t.UsuarioBaixaManualID);
            HasMany(t => t.Guias).WithMany().Map(m =>
            {
                m.ToTable("RecuperacaoCreditoParcelaGuia");
                m.MapLeftKey("RecuperacaoCreditoParcelaID");
                m.MapRightKey("GuiaID");
            });
        }
    }
}