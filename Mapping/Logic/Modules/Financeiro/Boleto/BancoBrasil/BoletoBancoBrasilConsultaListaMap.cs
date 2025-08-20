namespace Mapping.Logic.Modules.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoBancoBrasilConsultaListaMap : EntityTypeConfiguration<BoletoBancoBrasilConsultaLista>
    {
        public BoletoBancoBrasilConsultaListaMap()
        {
            HasKey(t => t.BoletoBancoBrasilConsultaListaID);

            Property(t => t.IndicadorSituacao).IsRequired().HasMaxLength(1);
            Property(t => t.ContaCaucao).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataInicioVencimento).HasMaxLength(10);
            Property(t => t.DataFimVencimento).HasMaxLength(10);
            Property(t => t.DataInicioRegistro).HasMaxLength(10);
            Property(t => t.DataFimRegistro).HasMaxLength(10);
            Property(t => t.DataInicioMovimento).HasMaxLength(10);
            Property(t => t.DataFimMovimento).HasMaxLength(10);
            Property(t => t.BoletoVencido).HasMaxLength(1);

            ToTable("BoletoBancoBrasilConsultaLista", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}