namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RecuperacaoCreditoSituacaoMap : EntityTypeConfiguration<RecuperacaoCreditoSituacao>
    {
        public RecuperacaoCreditoSituacaoMap()
        {
            HasKey(x => x.RecuperacaoCreditoSituacaoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCreditoSituacao", "dbo");

            HasRequired(t => t.RecuperacaoCredito).WithMany(t => t.Situacoes).HasForeignKey(t => t.RecuperacaoCreditoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}