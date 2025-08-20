namespace Mapping.Logic.Modules.Financeiro.Boleto
{
    using Domain.Logic.Entities.Financeiro.Boleto;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoHistoricoMap : EntityTypeConfiguration<BoletoHistorico>
    {
        public BoletoHistoricoMap()
        {
            HasKey(x => x.BoletoHistoricoID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("BoletoHistorico", "dbo");

            HasRequired(x => x.Boleto).WithMany(x => x.Historicos).HasForeignKey(x => x.BoletoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
        }
    }
}