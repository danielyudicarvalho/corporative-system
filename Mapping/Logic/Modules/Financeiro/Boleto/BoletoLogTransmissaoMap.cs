namespace Mapping.Logic.Modules.Financeiro.Boleto
{
    using Domain.Logic.Entities.Financeiro.Boleto;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoLogTransmissaoMap : EntityTypeConfiguration<BoletoLogTransmissao>
    {
        public BoletoLogTransmissaoMap()
        {
            HasKey(t => t.BoletoLogTransmissaoID);

            Property(t => t.MensagemRetorno).IsRequired().HasMaxLength(200);
            Property(t => t.OperacaoBoletoCaixaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("BoletoLogTransmissao", "dbo");

            HasRequired(t => t.Boleto).WithMany(t => t.LogsTransmissao).HasForeignKey(t => t.BoletoID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
        }
    }
}