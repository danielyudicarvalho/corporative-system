namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RecuperacaoCreditoParcelaTermoMap : EntityTypeConfiguration<RecuperacaoCreditoParcelaTermo>
    {
        public RecuperacaoCreditoParcelaTermoMap()
        {
            HasKey(x => x.RecuperacaoCreditoParcelaTermoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCreditoParcelaTermo", "dbo");

            HasRequired(t => t.RecuperacaoCredito).WithMany(t => t.ParcelasTermoConfissao).HasForeignKey(t => t.RecuperacaoCreditoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}