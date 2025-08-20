namespace Mapping.Logic.Modules.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoBancoBrasilLogApiMap : EntityTypeConfiguration<BoletoBancoBrasilLogApi>
    {
        public BoletoBancoBrasilLogApiMap()
        {
            HasKey(t => t.BoletoBancoBrasilLogApiID);

            Property(t => t.Acao).IsRequired().HasMaxLength(50);
            Property(t => t.Json).IsRequired();
            Property(t => t.Url).IsRequired().HasMaxLength(500);
            Property(t => t.StatusCode).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("BoletoBancoBrasilLogApi", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}