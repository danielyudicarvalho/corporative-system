namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.RecuperacaoCredito;
    public class RecuperacaoCreditoCalendarioMap : EntityTypeConfiguration<RecuperacaoCreditoCalendario>
    {
        public RecuperacaoCreditoCalendarioMap()
        {
            HasKey(x => x.RecuperacaoCreditoCalendarioID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCreditoCalendario", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
