namespace Mapping.Logic.Modules.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoBancoBrasilDetalheMap : EntityTypeConfiguration<BoletoBancoBrasilDetalhe>
    {
        public BoletoBancoBrasilDetalheMap()
        {
            HasKey(t => t.BoletoBancoBrasilDetalheID);

            Property(x => x.CodigoLinhaDigitavel).HasMaxLength(500);
            Property(x => x.DataCreditoLiquidacao).HasMaxLength(10);
            Property(x => x.DataRecebimentoTitulo).HasMaxLength(10);
            Property(x => x.CodigoEstadoTituloCobranca).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.CodigoOcorrenciaCartorio).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.CodigoTipoLiquidacao).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("BoletoBancoBrasilDetalhe", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasRequired(t => t.Log).WithMany().HasForeignKey(t => t.BoletoBancoBrasilLogApiID);
            HasRequired(t => t.Boleto).WithMany().HasForeignKey(t => t.BoletoID);
            HasOptional(t => t.BoletoBB).WithMany().HasForeignKey(t => t.BoletoBancoBrasilListaID);
        }
    }
}